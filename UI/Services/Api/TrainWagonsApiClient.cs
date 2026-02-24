using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using OpenApiValidator;
using TrainWagons;
using UI.Models;
using UI.Services;

namespace UI.Services.Api;

/// <summary>
/// Клиент для работы с сервером вагонов с валидацией OpenAPI.
/// </summary>
public sealed class TrainWagonsApiClient
{
  #region Объявление полей класса

  /// <summary>
  /// HTTP-клиент для выполнения запросов.
  /// </summary>
  private readonly HttpClient _client;

  /// <summary>
  /// Валидатор OpenAPI схем.
  /// </summary>
  private readonly OpenApiSchemaValidator _validator;

  /// <summary>
  /// Настройки сериализации JSON.
  /// </summary>
  private readonly JsonSerializerOptions _jsonOptions;

  #endregion

  #region Объявление констант

  private const string API_PREFIX = "/v1";

  #endregion

  #region Объявление конструкторов

  /// <summary>
  /// Конструктор клиента API.
  /// </summary>
  /// <param name="parBaseAddress">Базовый адрес сервера.</param>
  /// <param name="parSchemaPath">Путь к схеме OpenAPI.</param>
  public TrainWagonsApiClient(string parBaseAddress, string parSchemaPath)
  {
    var handler = new HttpClientHandler
    {
      ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator,
      UseProxy = false
    };

    var normalizedBase = parBaseAddress.EndsWith("/", StringComparison.Ordinal) ? parBaseAddress : $"{parBaseAddress}/";
    _client = new HttpClient(handler)
    {
      BaseAddress = new Uri(normalizedBase, UriKind.Absolute),
      Timeout = TimeSpan.FromSeconds(5)
    };

    _validator = new OpenApiSchemaValidator(parSchemaPath);

    _jsonOptions = new JsonSerializerOptions
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      PropertyNameCaseInsensitive = true
    };
    _jsonOptions.Converters.Add(new JsonStringEnumConverter());
    _jsonOptions.Converters.Add(new WagonJsonConverter());
  }

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Получение списка вагонов.
  /// </summary>
  /// <param name="parCancellationToken">Токен отмены.</param>
  public async Task<ApiResult<IReadOnlyList<Wagon>>> GetWagonsAsync(CancellationToken parCancellationToken)
  {
    try
    {
      const string schemaPath = "/wagon/list";
      var response = await _client.GetAsync($"{API_PREFIX}{schemaPath}", parCancellationToken);
      var content = await response.Content.ReadAsStringAsync();
      var statusCode = ((int)response.StatusCode).ToString();
      if (string.IsNullOrWhiteSpace(content))
      {
        return ApiResult<IReadOnlyList<Wagon>>.Fail($"Пустой ответ сервера ({response.StatusCode})");
      }

      var validation = _validator.ValidateResponse("GetWagonList", "get", schemaPath, content, statusCode);
      if (!validation.IsValid)
      {
        UiLogger.LogWarning($"Ответ /wagon/list не соответствует схеме: {validation.ErrorMessage}");
      }

      if (!response.IsSuccessStatusCode)
      {
        return ApiResult<IReadOnlyList<Wagon>>.Fail($"Ошибка получения списка: {response.StatusCode}");
      }

      var envelope = JsonSerializer.Deserialize<WagonListEnvelope>(content, _jsonOptions);
      if (envelope?.Wagons is { } wagons)
      {
        return ApiResult<IReadOnlyList<Wagon>>.Success(wagons);
      }

      return ApiResult<IReadOnlyList<Wagon>>.Fail("Пустой ответ сервера");
    }
    catch (Exception ex)
    {
      return ApiResult<IReadOnlyList<Wagon>>.Fail(FormatException(ex));
    }
  }

  /// <summary>
  /// Создание вагона.
  /// </summary>
  /// <param name="parWagon">Вагон.</param>
  /// <param name="parCancellationToken">Токен отмены.</param>
  public async Task<ApiResult<Wagon>> CreateAsync(Wagon parWagon, CancellationToken parCancellationToken)
  {
    const string schemaPath = "/wagon";
    const string operationId = "CreateWagon";
    var payload = JsonSerializer.Serialize(parWagon, parWagon.GetType(), _jsonOptions);

    try
    {
      UiLogger.LogApiRequest("POST", $"/wagon (Type={parWagon.TypeName}, Number={parWagon.Number})");
      var requestValidation = _validator.ValidateRequest(operationId, "post", schemaPath, payload);
      if (!requestValidation.IsValid)
      {
        UiLogger.LogWarning($"Запрос не прошел валидацию: {requestValidation.ErrorMessage}");
      }

      var response = await _client.PostAsync($"{API_PREFIX}{schemaPath}", CreateContent(payload), parCancellationToken);
      var content = await response.Content.ReadAsStringAsync();
      var statusCode = ((int)response.StatusCode).ToString();
      if (string.IsNullOrWhiteSpace(content))
      {
        if (!response.IsSuccessStatusCode)
        {
          return ApiResult<Wagon>.Fail($"Пустой ответ сервера ({response.StatusCode})");
        }

        return ApiResult<Wagon>.Success(parWagon);
      }

      var responseValidation = _validator.ValidateResponse(operationId, "post", schemaPath, content, statusCode);
      if (!responseValidation.IsValid)
      {
        return ApiResult<Wagon>.Fail($"Ответ не соответствует схеме: {responseValidation.ErrorMessage}");
      }

      if (!response.IsSuccessStatusCode)
      {
        var errorMsg = GetErrorFromContent(content);
        return ApiResult<Wagon>.Fail(errorMsg ?? $"Ошибка создания: {response.StatusCode}");
      }

      var envelope = JsonSerializer.Deserialize<CreatedEnvelope>(content, _jsonOptions);
      if (envelope?.Id > 0)
      {
        parWagon.Id = envelope.Id;
        return ApiResult<Wagon>.Success(parWagon);
      }

      return ApiResult<Wagon>.Success(parWagon);
    }
    catch (Exception ex)
    {
      return ApiResult<Wagon>.Fail(FormatException(ex));
    }
  }

  /// <summary>
  /// Обновление вагона.
  /// </summary>
  /// <param name="parWagon">Вагон.</param>
  /// <param name="parCancellationToken">Токен отмены.</param>
  public async Task<ApiResult<Wagon>> UpdateAsync(Wagon parWagon, CancellationToken parCancellationToken)
  {
    const string schemaTemplate = "/wagon/{id}";
    const string operationId = "UpdateWagon";
    var httpPath = $"{API_PREFIX}/wagon/{parWagon.Id}";
    var payload = JsonSerializer.Serialize(parWagon, parWagon.GetType(), _jsonOptions);

    try
    {
      UiLogger.LogApiRequest("PUT", $"/wagon/{parWagon.Id} (Id={parWagon.Id}, Type={parWagon.TypeName}, Number={parWagon.Number})");
      var requestValidation = _validator.ValidateRequest(operationId, "put", schemaTemplate, payload);
      if (!requestValidation.IsValid)
      {
        UiLogger.LogWarning($"Запрос не прошел валидацию: {requestValidation.ErrorMessage}");
      }

      var response = await _client.PutAsync(httpPath, CreateContent(payload), parCancellationToken);
      var content = await response.Content.ReadAsStringAsync();
      var statusCode = ((int)response.StatusCode).ToString();
      if (string.IsNullOrWhiteSpace(content))
      {
        if (!response.IsSuccessStatusCode)
        {
          return ApiResult<Wagon>.Fail($"Пустой ответ сервера ({response.StatusCode})");
        }

        return ApiResult<Wagon>.Success(parWagon);
      }

      var responseValidation = _validator.ValidateResponse(operationId, "put", schemaTemplate, content, statusCode);
      if (!responseValidation.IsValid)
      {
        return ApiResult<Wagon>.Fail($"Ответ не соответствует схеме: {responseValidation.ErrorMessage}");
      }

      if (!response.IsSuccessStatusCode)
      {
        var errorMsg = GetErrorFromContent(content);
        return ApiResult<Wagon>.Fail(errorMsg ?? $"Ошибка обновления: {response.StatusCode}");
      }

      return ApiResult<Wagon>.Success(parWagon);
    }
    catch (Exception ex)
    {
      return ApiResult<Wagon>.Fail(FormatException(ex));
    }
  }

  /// <summary>
  /// Удаление вагона.
  /// </summary>
  /// <param name="parWagon">Вагон.</param>
  /// <param name="parCancellationToken">Токен отмены.</param>
  public async Task<ApiResult<bool>> DeleteAsync(Wagon parWagon, CancellationToken parCancellationToken)
  {
    const string schemaTemplate = "/wagon/{id}";
    const string operationId = "DeleteWagon";
    var httpPath = $"{API_PREFIX}/wagon/{parWagon.Id}";

    try
    {
      UiLogger.LogApiRequest("DELETE", $"/wagon/{parWagon.Id} (Id={parWagon.Id}, Type={parWagon.TypeName}, Number={parWagon.Number})");
      var response = await _client.DeleteAsync(httpPath, parCancellationToken);
      var content = await response.Content.ReadAsStringAsync();
      var statusCode = ((int)response.StatusCode).ToString();
      if (string.IsNullOrWhiteSpace(content))
      {
        if (!response.IsSuccessStatusCode)
        {
          return ApiResult<bool>.Fail($"Пустой ответ сервера ({response.StatusCode})");
        }

        return ApiResult<bool>.Success(true);
      }

      var responseValidation = _validator.ValidateResponse(operationId, "delete", schemaTemplate, content, statusCode);
      if (!responseValidation.IsValid)
      {
        return ApiResult<bool>.Fail($"Ответ не соответствует схеме: {responseValidation.ErrorMessage}");
      }

      if (!response.IsSuccessStatusCode)
      {
        var errorMsg = GetErrorFromContent(content);
        return ApiResult<bool>.Fail(errorMsg ?? $"Ошибка удаления: {response.StatusCode}");
      }

      return ApiResult<bool>.Success(true);
    }
    catch (Exception ex)
    {
      return ApiResult<bool>.Fail(FormatException(ex));
    }
  }

  private static StringContent CreateContent(string parPayload) => new(parPayload, Encoding.UTF8, "application/json");

  private string? GetErrorFromContent(string parContent)
  {
    if (string.IsNullOrWhiteSpace(parContent))
    {
      return null;
    }

    try
    {
      var document = JsonSerializer.Deserialize<ErrorEnvelope>(parContent, _jsonOptions);
      if (document?.Errors?.Length > 0)
      {
        return string.Join(Environment.NewLine, document.Errors);
      }

      return document?.Status?.Description;
    }
    catch
    {
      return null;
    }
  }

  private static string FormatException(Exception parEx)
  {
    if (parEx is TaskCanceledException)
    {
      return "Сервер недоступен или превышен таймаут ожидания ответа";
    }

    if (parEx is HttpRequestException)
    {
      return $"Сервер недоступен: {parEx.Message}";
    }

    return parEx.InnerException is null ? parEx.Message : $"{parEx.Message} ({parEx.InnerException.Message})";
  }

  private sealed record StatusEnvelope(int Code, string Description);

  private sealed record WagonListEnvelope
  {
    public StatusEnvelope? Status { get; init; }

    public List<Wagon>? Wagons { get; init; }
  }

  private sealed record CreatedEnvelope
  {
    public StatusEnvelope? Status { get; init; }

    public int Id { get; init; }
  }

  private sealed record ErrorEnvelope
  {
    public StatusEnvelope? Status { get; init; }

    public string[]? Errors { get; init; }
  }

  #endregion
}