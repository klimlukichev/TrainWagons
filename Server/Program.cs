using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TrainWagons;
using OpenApiValidator;
using Server;

var builder = WebApplication.CreateBuilder(args);
Console.OutputEncoding = Encoding.UTF8;

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Warning);

builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAll", policy =>
  {
    policy.AllowAnyOrigin()
      .AllowAnyHeader()
      .AllowAnyMethod();
  });
});

builder.WebHost.UseUrls("http://127.0.0.1:5000", "https://127.0.0.1:5001");

var app = builder.Build();
app.UseCors("AllowAll");

// Middleware для логирования запросов
app.Use(async (ctx, next) =>
{
  var sw = Stopwatch.StartNew();
  ServerLogger.LogRequest(ctx.Request.Method, ctx.Request.Path);
  
  await next();
  
  sw.Stop();
  ServerLogger.LogResponse(ctx.Response.StatusCode, sw.Elapsed.TotalMilliseconds);
});

var jsonOptions = new JsonSerializerOptions
{
  PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
  PropertyNameCaseInsensitive = true,
  WriteIndented = true
};
jsonOptions.Converters.Add(new JsonStringEnumConverter());
jsonOptions.Converters.Add(new WagonJsonConverter());

var schemaPath = Path.Combine(AppContext.BaseDirectory, "TrainWagonsOpenApi.json");
var validator = new OpenApiSchemaValidator(schemaPath);
var repositoryPath = Path.Combine(AppContext.BaseDirectory, "wagons.json");
var repository = new WagonRepository(repositoryPath);

// Словарь для сопоставления строковых имен типов вагонов с их CLR-типами.
var wagonTypes = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
{
  ["EconomyPassengerWagon"] = typeof(EconomyPassengerWagon),
  ["LuxPassengerWagon"] = typeof(LuxPassengerWagon),
  ["RefrigeratedFreightWagon"] = typeof(RefrigeratedFreightWagon),
  ["TankFreightWagon"] = typeof(TankFreightWagon)
};

var api = app.MapGroup("/v1");

api.MapGet("/wagon/list", () =>
{
  var result = repository.GetAll();
  if (!result.IsSuccess)
  {
      return HandleRepositoryError(result);
  }

  var wagons = result.Data!;
  var response = new
  {
    status = new { code = 200, description = "OK" },
    wagons
  };

  ValidateResponse("GetWagonList", "get", "/wagon/list", response, "200");
  return Results.Json(response, jsonOptions);
});

api.MapGet("/wagon/{id}", GetWagonById);
api.MapPost("/wagon", async (HttpRequest request) => await CreateWagonAsync(request));
api.MapPut("/wagon/{id}", async (HttpRequest request) => await UpdateWagonAsync(request));
api.MapDelete("/wagon/{id}", DeleteWagon);

ServerLogger.LogInfo("Сервер запущен на https://127.0.0.1:5001/v1");
ServerLogger.LogInfo("Сервер запущен на http://127.0.0.1:5000/v1");
app.Run();

/// <summary>
/// Обрабатывает GET-запрос для получения вагона по его идентификатору.
/// </summary>
/// <param name="parRequest">Объект HTTP-запроса.</param>
/// <returns>Результат HTTP-ответа, содержащий вагон или ошибку.</returns>
IResult GetWagonById(HttpRequest parRequest)
{
  if (!parRequest.RouteValues.TryGetValue("id", out var idValue) || !int.TryParse(idValue?.ToString(), out var parId))
  {
    ServerLogger.LogWarning("GetWagonById: Invalid ID in route values.");
    return BadRequest("Invalid ID format.");
  }

  ServerLogger.LogInfo($"GetWagonById method entered for ID: {parId}");
  try
  {
    var result = repository.GetById(parId);
    if (!result.IsSuccess)
    {
       return HandleRepositoryError(result);
    }
    
    var wagon = result.Data;
    if (wagon is null)
    {
      ServerLogger.LogWarning($"GetWagonById: Wagon with ID {parId} not found.");
      return NotFound();
    }

    var response = new
    {
      status = new { code = 200, description = "OK" },
      wagon
    };

    ValidateResponse("GetWagon", "get", "/wagon/{id}", response, "200");
    return Results.Json(response, jsonOptions);
  }
  catch (Exception ex)
  {
    return HandleException(ex);
  }
}

/// <summary>
/// Обрабатывает POST-запрос для создания нового вагона.
/// </summary>
/// <param name="parRequest">Объект HTTP-запроса.</param>
/// <returns>Результат HTTP-ответа, содержащий ID нового вагона или ошибку.</returns>
async Task<IResult> CreateWagonAsync(HttpRequest parRequest)
{
  try
  {
    var jsonString = await ReadBodyAsync(parRequest);
    var validationResult = validator.ValidateRequest("CreateWagon", "post", "/wagon", jsonString);
    if (!validationResult.IsValid)
    {
      var msg = validationResult.ErrorMessage ?? "Ошибка валидации схемы";
      ServerLogger.LogWarning($"CreateWagon: schema validation failed: {msg}");
      return ValidationFailed([msg]);
    }

    var wagon = DeserializeWagon(jsonString);
    if (wagon is null)
    {
      ServerLogger.LogWarning("CreateWagon: deserialize returned null");
      return BadRequest("Некорректный JSON или typeName");
    }

    wagon.Id = 0;
    var repoResult = repository.Add(wagon);
    if (!repoResult.IsSuccess)
    {
      ServerLogger.LogWarning($"CreateWagon: repository operation failed: {string.Join(", ", repoResult.Errors)}");
      return HandleRepositoryError(repoResult);
    }

    var createdId = repoResult.Data;
    wagon.Id = createdId;

    ServerLogger.LogDatabase("CREATE", $"Added {wagon.TypeName} with ID {wagon.Id}");

    var response = new
    {
      status = new { code = 201, description = "Created" },
      id = wagon.Id
    };

    ValidateResponse("CreateWagon", "post", "/wagon", response, "201");
    return Results.Json(response, jsonOptions, statusCode: 201);
  }
  catch (Exception ex)
  {
    return HandleException(ex);
  }
}

/// <summary>
/// Обрабатывает PUT-запрос для обновления существующего вагона.
/// </summary>
/// <param name="parRequest">Объект HTTP-запроса.</param>
/// <returns>Результат HTTP-ответа, содержащий статус операции или ошибку.</returns>
async Task<IResult> UpdateWagonAsync(HttpRequest parRequest)
{
  if (!parRequest.RouteValues.TryGetValue("id", out var idValue) || !int.TryParse(idValue?.ToString(), out var parId))
  {
    ServerLogger.LogWarning("UpdateWagonAsync: Invalid ID in route values.");
    return BadRequest("Invalid ID format.");
  }
  
  try
  {
    var jsonString = await ReadBodyAsync(parRequest);
    var validationResult = validator.ValidateRequest("UpdateWagon", "put", "/wagon/{id}", jsonString);
    if (!validationResult.IsValid)
    {
      var msg = validationResult.ErrorMessage ?? "Ошибка валидации схемы";
      ServerLogger.LogWarning($"UpdateWagon: schema validation failed: {msg}");
      return ValidationFailed([msg]);
    }

    var wagon = DeserializeWagon(jsonString);
    if (wagon is null)
    {
      ServerLogger.LogWarning("UpdateWagon: deserialize returned null");
      return BadRequest("Некорректный JSON или typeName");
    }

    if (wagon.Id != 0 && wagon.Id != parId)
    {
      return ValidationFailed(["ID в пути не совпадает с ID в теле запроса"]);
    }

    wagon.Id = parId;
    var repoResult = repository.Update(wagon);
    if (!repoResult.IsSuccess)
    {
      ServerLogger.LogWarning($"UpdateWagon: repository operation failed: {string.Join(", ", repoResult.Errors)}");
      return HandleRepositoryError(repoResult);
    }

    ServerLogger.LogDatabase("UPDATE", $"Updated wagon ID {parId}");

    var response = new
    {
      status = new { code = 200, description = "Updated" }
    };

    ValidateResponse("UpdateWagon", "put", "/wagon/{id}", response, "200");
    return Results.Json(response, jsonOptions);
  }
  catch (Exception ex)
  {
    return HandleException(ex);
  }
}

/// <summary>
/// Обрабатывает DELETE-запрос для удаления вагона по его идентификатору.
/// </summary>
/// <param name="parRequest">Объект HTTP-запроса.</param>
/// <returns>Результат HTTP-ответа, содержащий статус операции или ошибку.</returns>
IResult DeleteWagon(HttpRequest parRequest)
{
  if (!parRequest.RouteValues.TryGetValue("id", out var idValue) || !int.TryParse(idValue?.ToString(), out var parId))
  {
    ServerLogger.LogWarning("DeleteWagon: Invalid ID in route values.");
    return BadRequest("Invalid ID format.");
  }
  
  ServerLogger.LogInfo($"DeleteWagon method entered for ID: {parId}");
  try
  {
    var getResult = repository.GetById(parId);
    if (!getResult.IsSuccess)
    {
         return HandleRepositoryError(getResult);
    }

    if (getResult.Data is null)
    {
      ServerLogger.LogWarning($"DeleteWagon: Wagon with ID {parId} not found.");
      return NotFound();
    }

    var deleteResult = repository.Delete(parId);
    if (!deleteResult.IsSuccess)
    {
      ServerLogger.LogWarning($"DeleteWagon: repository operation failed: {string.Join(", ", deleteResult.Errors)}");
      return HandleRepositoryError(deleteResult);
    }

    ServerLogger.LogDatabase("DELETE", $"Deleted wagon ID {parId}");

    var response = new
    {
      status = new { code = 200, description = "Deleted" }
    };

    ValidateResponse("DeleteWagon", "delete", "/wagon/{id}", response, "200");
    return Results.Json(response, jsonOptions);
  }
  catch (Exception ex)
  {
    return HandleException(ex);
  }
}

/// <summary>
/// Десериализует JSON-строку в объект <see cref="Wagon"/>, используя информацию о типе.
/// </summary>
/// <param name="parJsonString">JSON-строка для десериализации.</param>
/// <returns>Объект <see cref="Wagon"/> или null, если десериализация не удалась.</returns>
Wagon? DeserializeWagon(string parJsonString)
{
  using var document = JsonDocument.Parse(parJsonString);
  if (!document.RootElement.TryGetProperty("typeName", out var typeElement))
  {
    ServerLogger.LogWarning("DeserializeWagon: missing typeName");
    return null;
  }

  var typeName = typeElement.GetString();
  if (string.IsNullOrWhiteSpace(typeName) || !wagonTypes.TryGetValue(typeName, out var clrType))
  {
    ServerLogger.LogWarning($"DeserializeWagon: unknown or empty typeName '{typeName}'");
    return null;
  }

  var wagon = (Wagon?)JsonSerializer.Deserialize(parJsonString, clrType, jsonOptions);
  if (wagon is null)
  {
    ServerLogger.LogWarning("DeserializeWagon: deserialization returned null");
    return null;
  }

  if (string.Equals(wagon.TypeName, typeName, StringComparison.OrdinalIgnoreCase))
  {
    return wagon;
  }
  
  ServerLogger.LogWarning($"DeserializeWagon: typeName mismatch payload '{typeName}' vs object '{wagon.TypeName}'");
  return null;

}

/// <summary>
/// Асинхронно считывает тело HTTP-запроса в виде строки.
/// </summary>
/// <param name="parRequest">HTTP-запрос.</param>
/// <returns>Строка, содержащая тело запроса.</returns>
static async Task<string> ReadBodyAsync(HttpRequest parRequest)
{
  parRequest.EnableBuffering();
  using var reader = new StreamReader(parRequest.Body, leaveOpen: true);
  var jsonString = await reader.ReadToEndAsync();
  parRequest.Body.Position = 0;
  return jsonString;
}

/// <summary>
/// Возвращает результат HTTP 400 Bad Request с информацией о неудачной валидации.
/// </summary>
/// <param name="parErrors">Список ошибок валидации.</param>
/// <returns>Объект <see cref="IResult"/> для HTTP-ответа.</returns>
IResult ValidationFailed(IEnumerable<string> parErrors)
{
  var errList = parErrors.ToArray();
  var response = new
  {
    status = new { code = 400, description = "Validation Failed" },
    errors = errList
  };
  return Results.Json(response, jsonOptions, statusCode: 400);
}

/// <summary>
/// Возвращает результат HTTP 400 Bad Request с указанным сообщением.
/// </summary>
/// <param name="parMessage">Сообщение об ошибке.</param>
/// <returns>Объект <see cref="IResult"/> для HTTP-ответа.</returns>
IResult BadRequest(string parMessage)
{
  var response = new
  {
    status = new { code = 400, description = parMessage }
  };
  return Results.Json(response, jsonOptions, statusCode: 400);
}

/// <summary>
/// Возвращает результат HTTP 404 Not Found.
/// </summary>
/// <returns>Объект <see cref="IResult"/> для HTTP-ответа.</returns>
IResult NotFound()
{
  var response = new
  {
    status = new { code = 404, description = "Not Found" }
  };
  return Results.Json(response, jsonOptions, statusCode: 404);
}

/// <summary>
/// Обрабатывает исключения, возвращая стандартизированный HTTP 500 Internal Server Error.
/// </summary>
/// <param name="parEx">Возникшее исключение.</param>
/// <returns>Объект <see cref="IResult"/> для HTTP-ответа с информацией об ошибке.</returns>
IResult HandleException(Exception parEx)
{
  ServerLogger.LogError($"Ошибка: {parEx.Message}");
  var response = new
  {
    status = new { code = 500, description = parEx.Message }
  };
  return Results.Json(response, jsonOptions, statusCode: 500);
}

/// <summary>
/// Обрабатывает ошибки, возникающие при работе с репозиторием.
/// </summary>
/// <typeparam name="T">Тип данных, с которым работает репозиторий.</typeparam>
/// <param name="parResult">Результат операции репозитория, содержащий ошибки.</param>
/// <returns>Объект <see cref="IResult"/> для HTTP-ответа, соответствующий типу ошибки репозитория.</returns>
IResult HandleRepositoryError<T>(RepositoryResult<T> parResult)
{
    if (parResult.IsSystemError)
    {
        var msg = parResult.Errors.FirstOrDefault() ?? "Внутренняя ошибка сервера";
        ServerLogger.LogError($"System Error: {msg}");
        var response = new
        {
            status = new { code = 500, description = msg }
        };
        return Results.Json(response, jsonOptions, statusCode: 500);
    }
    
    return ValidationFailed(parResult.Errors);
}

/// <summary>
/// Валидирует исходящий HTTP-ответ на соответствие схеме OpenAPI.
/// </summary>
/// <param name="parOperationId">Идентификатор операции OpenAPI.</param>
/// <param name="parMethod">HTTP-метод (например, "get", "post").</param>
/// <param name="parPath">Путь API-запроса.</param>
/// <param name="parPayload">Объект ответа для валидации.</param>
/// <param name="parStatusCode">HTTP-статус код ответа.</param>
void ValidateResponse(string parOperationId, string parMethod, string parPath, object parPayload, string parStatusCode)
{
  try
  {
    var serialized = JsonSerializer.Serialize(parPayload, jsonOptions);
    var validationResult = validator.ValidateResponse(parOperationId, parMethod, parPath, serialized, parStatusCode);
    if (!validationResult.IsValid)
    {
      ServerLogger.LogWarning($"Предупреждение: ответ не прошёл валидацию: {validationResult.ErrorMessage}");
    }
  }
  catch (Exception ex)
  {
    ServerLogger.LogError($"Ошибка валидации ответа: {ex.Message}");
  }
}
