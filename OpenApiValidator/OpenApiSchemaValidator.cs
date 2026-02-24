using System.Text.Json;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Readers;

namespace OpenApiValidator;

/// <summary>
/// Валидатор запросов и ответов по схеме OpenAPI.
/// </summary>
public class OpenApiSchemaValidator
{
  #region Объявление полей класса

  /// <summary>
  /// Документ OpenAPI, загруженный из файла.
  /// </summary>
  private readonly OpenApiDocument _openApiDocument;

  #endregion

  #region Объявление конструкторов

  /// <summary>
  /// Конструктор с загрузкой схемы из файла.
  /// </summary>
  /// <param name="parSchemaFilePath">Путь к файлу схемы OpenAPI.</param>
  public OpenApiSchemaValidator(string parSchemaFilePath)
  {
    if (!File.Exists(parSchemaFilePath))
    {
      throw new FileNotFoundException($"OpenAPI schema file not found: {parSchemaFilePath}");
    }

    var schemaJson = File.ReadAllText(parSchemaFilePath);
    var reader = new OpenApiStringReader();
    _openApiDocument = reader.Read(schemaJson, out var diagnostic);

    if (diagnostic.Errors.Count > 0)
    {
      throw new InvalidOperationException($"OpenAPI schema validation errors: {string.Join(", ", diagnostic.Errors)}");
    }
  }

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Валидация входящего запроса.
  /// </summary>
  /// <param name="parOperationId">Идентификатор операции.</param>
  /// <param name="parMethod">HTTP-метод.</param>
  /// <param name="parPath">Путь запроса.</param>
  /// <param name="parJsonPayload">Тело запроса.</param>
  public ValidationResult ValidateRequest(string parOperationId, string parMethod, string parPath, string parJsonPayload)
  {
    try
    {
      var operation = FindOperation(parOperationId, parMethod, parPath);
      var requestBody = ResolveRequestBody(operation?.RequestBody);

      if (requestBody?.Content?.ContainsKey("application/json") != true)
      {
        return ValidationResult.Success();
      }
      
      var schema = requestBody.Content["application/json"].Schema;
      return ValidateAgainstSchema(parJsonPayload, schema);
    }
    catch (Exception ex)
    {
      return ValidationResult.Error($"Validation error: {ex.Message}");
    }
  }

  /// <summary>
  /// Валидация исходящего ответа.
  /// </summary>
  /// <param name="parOperationId">Идентификатор операции.</param>
  /// <param name="parMethod">HTTP-метод.</param>
  /// <param name="parPath">Путь запроса.</param>
  /// <param name="parJsonPayload">Тело ответа.</param>
  /// <param name="parStatusCode">Код статуса.</param>
  public ValidationResult ValidateResponse(string parOperationId, string parMethod, string parPath, string parJsonPayload, string parStatusCode = "200")
  {
    try
    {
      var operation = FindOperation(parOperationId, parMethod, parPath);
      if (operation?.Responses?.ContainsKey(parStatusCode) != true)
      {
        return ValidationResult.Success();
      }
      
      var response = ResolveResponse(operation.Responses[parStatusCode]);
      if (response?.Content?.ContainsKey("application/json") != true)
      {
        return ValidationResult.Success();
      }
      
      var schema = response.Content["application/json"].Schema;
      return ValidateAgainstSchema(parJsonPayload, schema);

    }
    catch (Exception ex)
    {
      return ValidationResult.Error($"Validation error: {ex.Message}");
    }
  }

  /// <summary>
  /// Поиск операции в документе OpenAPI.
  /// </summary>
  /// <param name="parOperationId">ID операции.</param>
  /// <param name="parMethod">HTTP метод.</param>
  /// <param name="parPath">Путь запроса.</param>
  private OpenApiOperation FindOperation(string parOperationId, string parMethod, string parPath)
  {
    if (!_openApiDocument.Paths.TryGetValue(parPath, out var pathItem))
    {
      throw new InvalidOperationException($"Path {parPath} not found in OpenAPI schema");
    }

    var operationType = parMethod.ToLower() switch
    {
      "get" => OperationType.Get,
      "post" => OperationType.Post,
      "put" => OperationType.Put,
      "delete" => OperationType.Delete,
      _ => throw new InvalidOperationException($"Unsupported HTTP method: {parMethod}")
    };

    if (!pathItem.Operations.TryGetValue(operationType, out var operation))
    {
      throw new InvalidOperationException($"Operation {parMethod} not found for path {parPath}");
    }

    if (operation.OperationId != parOperationId)
    {
      throw new InvalidOperationException($"Operation ID mismatch. Expected: {parOperationId}, Actual: {operation.OperationId}");
    }

    return operation;
  }

  /// <summary>
  /// Валидация JSON против схемы.
  /// </summary>
  /// <param name="parJsonPayload">JSON строка.</param>
  /// <param name="parSchema">Схема OpenAPI.</param>
  private ValidationResult ValidateAgainstSchema(string parJsonPayload, OpenApiSchema parSchema)
  {
    try
    {
      parSchema = ResolveSchema(parSchema);
      using var document = JsonDocument.Parse(parJsonPayload);
      var errors = new List<string>();

      ValidateJsonElement(document.RootElement, parSchema, errors, "");

      return errors.Count != 0
        ? ValidationResult.Error(string.Join(Environment.NewLine, errors))
        : ValidationResult.Success();
    }
    catch (JsonException ex)
    {
      return ValidationResult.Error($"Invalid JSON: {ex.Message}");
    }
  }

  /// <summary>
  /// Рекурсивная валидация элемента JSON.
  /// </summary>
  /// <param name="parElement">Элемент JSON.</param>
  /// <param name="parSchema">Схема элемента.</param>
  /// <param name="parErrors">Список ошибок для заполнения.</param>
  /// <param name="parPath">Текущий путь валидации.</param>
  private void ValidateJsonElement(JsonElement parElement, OpenApiSchema parSchema, List<string> parErrors, string parPath)
  {
    parSchema = ResolveSchema(parSchema);

    if (parSchema.AllOf is { Count: > 0 })
    {
      foreach (var allOfSchema in parSchema.AllOf)
      {
        ValidateJsonElement(parElement, allOfSchema, parErrors, parPath);
      }
    }

    if (parSchema.OneOf is { Count: > 0 })
    {
      var discriminatorSchema = TrySelectByDiscriminator(parElement, parSchema);
      if (discriminatorSchema != null)
      {
        var discriminatorErrors = new List<string>();
        ValidateJsonElement(parElement, discriminatorSchema, discriminatorErrors, parPath);
        if (discriminatorErrors.Count == 0)
        {
          return;
        }

        parErrors.AddRange(discriminatorErrors);
        return;
      }

      List<string>? bestErrors = null;
      var oneOfValid = false;
      foreach (var oneOfSchema in parSchema.OneOf)
      {
        var candidateErrors = new List<string>();
        ValidateJsonElement(parElement, oneOfSchema, candidateErrors, parPath);
        if (candidateErrors.Count == 0)
        {
          oneOfValid = true;
          break;
        }

        if (bestErrors == null || candidateErrors.Count < bestErrors.Count)
        {
          bestErrors = candidateErrors;
        }
      }

      if (oneOfValid)
      {
        return;
      }
      
      var details = bestErrors is { Count: > 0 }
        ? $" ({string.Join("; ", bestErrors)})"
        : string.Empty;
      parErrors.Add($"{FormatPrefix(parPath)}Does not match any of the expected schemas{details}");

      return;
    }

    if (parSchema.Type != null && !IsTypeMatch(parElement.ValueKind, parSchema.Type))
    {
      parErrors.Add($"{FormatPrefix(parPath)}Expected type {parSchema.Type}, got {parElement.ValueKind}");
      return;
    }

    if (parElement.ValueKind == JsonValueKind.Object && parSchema.Required != null)
    {
      foreach (var requiredField in parSchema.Required)
      {
        if (TryGetPropertyInsensitive(parElement, requiredField, out _))
        {
          continue;
        }
        
        var requiredPath = string.IsNullOrEmpty(parPath) ? requiredField : $"{parPath}.{requiredField}";
        parErrors.Add($"Missing required property: {requiredPath}");
      }
    }

    switch (parElement.ValueKind)
    {
      case JsonValueKind.Object when parSchema.Properties != null:
      {
        foreach (var (propertyName, propertySchema) in parSchema.Properties)
        {
          var fullPath = string.IsNullOrEmpty(parPath) ? propertyName : $"{parPath}.{propertyName}";

          if (TryGetPropertyInsensitive(parElement, propertyName, out var propertyValue))
          {
            ValidatePropertyValue(propertyValue, propertySchema, parErrors, fullPath);
          }
        }

        break;
      }
      case JsonValueKind.Array when parSchema.Items != null:
      {
        var index = 0;
        foreach (var item in parElement.EnumerateArray())
        {
          ValidateJsonElement(item, parSchema.Items, parErrors, $"{parPath}[{index}]");
          index++;
        }

        break;
      }
    }
  }

  /// <summary>
  /// Валидация значения свойства.
  /// </summary>
  /// <param name="parValue">Значение свойства.</param>
  /// <param name="parSchema">Схема свойства.</param>
  /// <param name="parErrors">Список ошибок.</param>
  /// <param name="parPath">Путь к свойству.</param>
  private void ValidatePropertyValue(JsonElement parValue, OpenApiSchema parSchema, List<string> parErrors, string parPath)
  {
    parSchema = ResolveSchema(parSchema);

    if (parSchema.AllOf is { Count: > 0 })
    {
      foreach (var allOfSchema in parSchema.AllOf)
      {
        ValidatePropertyValue(parValue, allOfSchema, parErrors, parPath);
      }
    }

    switch (parValue.ValueKind)
    {
      case JsonValueKind.String when parSchema.Type == "string":
      {
        var stringValue = parValue.GetString()!;
        if (parSchema.MinLength.HasValue && stringValue.Length < parSchema.MinLength.Value)
        {
          parErrors.Add($"{FormatPrefix(parPath)}String length ({stringValue.Length}) less than minimum ({parSchema.MinLength})");
        }

        if (parSchema.MaxLength.HasValue && stringValue.Length > parSchema.MaxLength.Value)
        {
          parErrors.Add($"{FormatPrefix(parPath)}String length ({stringValue.Length}) exceeds maximum ({parSchema.MaxLength})");
        }

        break;
      }
      case JsonValueKind.Number when (parSchema.Type == "number" || parSchema.Type == "integer"):
      {
        var numericValue = parValue.GetDecimal();
        if (parSchema.Minimum.HasValue && numericValue < parSchema.Minimum.Value)
        {
          parErrors.Add($"{FormatPrefix(parPath)}Value ({numericValue}) less than minimum ({parSchema.Minimum})");
        }

        if (parSchema.Maximum.HasValue && numericValue > parSchema.Maximum.Value)
        {
          parErrors.Add($"{FormatPrefix(parPath)}Value ({numericValue}) exceeds maximum ({parSchema.Maximum})");
        }

        break;
      }
      case JsonValueKind.True or JsonValueKind.False when parSchema.Type == "boolean":
        break;
      case JsonValueKind.Object:
      case JsonValueKind.Array:
        ValidateJsonElement(parValue, parSchema, parErrors, parPath);
        break;
      default:
      {
        if (parSchema.Enum != null)
        {
          var stringValue = parValue.ValueKind == JsonValueKind.String ? parValue.GetString() : parValue.ToString();
          if (parSchema.Enum.All(e => e.ToString() != stringValue))
          {
            parErrors.Add($"{FormatPrefix(parPath)}Value '{stringValue}' is not in allowed values: {string.Join(", ", parSchema.Enum)}");
          }
        }

        break;
      }
    }
  }

  /// <summary>
  /// Проверка соответствия типа значения и типа схемы.
  /// </summary>
  /// <param name="parValueKind">Тип значения JSON.</param>
  /// <param name="parSchemaType">Тип из схемы.</param>
  private static bool IsTypeMatch(JsonValueKind parValueKind, string parSchemaType)
  {
    return parSchemaType switch
    {
      "string" => parValueKind == JsonValueKind.String,
      "number" => parValueKind == JsonValueKind.Number,
      "integer" => parValueKind == JsonValueKind.Number,
      "boolean" => parValueKind == JsonValueKind.True || parValueKind == JsonValueKind.False,
      "object" => parValueKind == JsonValueKind.Object,
      "array" => parValueKind == JsonValueKind.Array,
      _ => true
    };
  }

  /// <summary>
  /// Разрешение ссылки на схему.
  /// </summary>
  /// <param name="parSchema">Схема для разрешения.</param>
  private OpenApiSchema ResolveSchema(OpenApiSchema parSchema)
  {
    if (parSchema.Reference?.Id is { } id && _openApiDocument.Components.Schemas.TryGetValue(id, out var resolved))
    {
      return resolved;
    }

    return parSchema;
  }

  /// <summary>
  /// Разрешение ссылки на тело запроса.
  /// </summary>
  /// <param name="parRequestBody">Тело запроса.</param>
  private OpenApiRequestBody? ResolveRequestBody(OpenApiRequestBody? parRequestBody)
  {
    if (parRequestBody?.Reference?.Id is { } id && _openApiDocument.Components.RequestBodies.TryGetValue(id, out var resolved))
    {
      return resolved;
    }

    return parRequestBody;
  }

  /// <summary>
  /// Разрешение ссылки на ответ.
  /// </summary>
  /// <param name="parResponse">Ответ.</param>
  private OpenApiResponse? ResolveResponse(OpenApiResponse? parResponse)
  {
    if (parResponse?.Reference?.Id is { } id && _openApiDocument.Components.Responses.TryGetValue(id, out var resolved))
    {
      return resolved;
    }

    return parResponse;
  }

  /// <summary>
  /// Форматирование префикса пути для ошибок.
  /// </summary>
  /// <param name="parPath">Путь.</param>
  private static string FormatPrefix(string parPath) =>
    string.IsNullOrEmpty(parPath) ? string.Empty : $"{parPath}: ";

  /// <summary>
  /// Попытка получить свойство JSON без учета регистра.
  /// </summary>
  /// <param name="parElement">Объект JSON.</param>
  /// <param name="parPropertyName">Имя свойства.</param>
  /// <param name="outValue">Возвращаемое значение.</param>
  private static bool TryGetPropertyInsensitive(JsonElement parElement, string parPropertyName, out JsonElement outValue)
  {
    if (parElement.ValueKind == JsonValueKind.Object)
    {
      if (parElement.TryGetProperty(parPropertyName, out outValue))
      {
        return true;
      }

      foreach (var property in parElement.EnumerateObject())
      {
        if (!string.Equals(property.Name, parPropertyName, StringComparison.OrdinalIgnoreCase))
        {
          continue;
        }
        outValue = property.Value;
        return true;
      }
    }

    outValue = default;
    return false;
  }

  /// <summary>
  /// Выбор схемы на основе дискриминатора.
  /// </summary>
  /// <param name="parElement">Элемент JSON.</param>
  /// <param name="parSchema">Родительская схема.</param>
  private OpenApiSchema? TrySelectByDiscriminator(JsonElement parElement, OpenApiSchema parSchema)
  {
    var discriminatorProperty = parSchema.Discriminator?.PropertyName ?? "typeName";
    if (string.IsNullOrWhiteSpace(discriminatorProperty) || parElement.ValueKind != JsonValueKind.Object)
    {
      return null;
    }

    if (!parElement.TryGetProperty(discriminatorProperty, out var discriminatorValueElement) ||
        discriminatorValueElement.ValueKind != JsonValueKind.String)
    {
      return null;
    }

    var discriminatorValue = discriminatorValueElement.GetString();
    if (string.IsNullOrWhiteSpace(discriminatorValue) || parSchema.OneOf == null)
    {
      return null;
    }

    foreach (var oneOfSchema in parSchema.OneOf)
    {
      var resolved = ResolveSchema(oneOfSchema);
      var candidateId = oneOfSchema.Reference?.Id ?? resolved.Reference?.Id;
      if (!string.IsNullOrWhiteSpace(candidateId) &&
          candidateId.Contains(discriminatorValue, StringComparison.OrdinalIgnoreCase))
      {
        return resolved;
      }

      if (string.Equals(resolved.Title, discriminatorValue, StringComparison.OrdinalIgnoreCase))
      {
        return resolved;
      }
    }

    return null;
  }

  #endregion
}