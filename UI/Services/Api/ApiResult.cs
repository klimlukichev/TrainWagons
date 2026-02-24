namespace UI.Services.Api;

/// <summary>
/// Результат вызова API с данными или ошибкой.
/// </summary>
public sealed class ApiResult<T>
{
  /// <summary>
  /// Признак успешного результата.
  /// </summary>
  public bool IsSuccess { get; private set; }

  /// <summary>
  /// Данные ответа.
  /// </summary>
  public T? Data { get; private set; }

  /// <summary>
  /// Сообщение об ошибке.
  /// </summary>
  public string? Error { get; private set; }

  private ApiResult()
  {
  }

  /// <summary>
  /// Создаёт успешный результат.
  /// </summary>
  /// <param name="data">Данные ответа.</param>
  /// <returns>Экземпляр <see cref="ApiResult{T}"/>.</returns>
  public static ApiResult<T> Success(T data)
  {
    return new ApiResult<T>
    {
      IsSuccess = true,
      Data = data,
      Error = null
    };
  }

  /// <summary>
  /// Создаёт неуспешный результат.
  /// </summary>
  /// <param name="error">Описание ошибки.</param>
  /// <returns>Экземпляр <see cref="ApiResult{T}"/>.</returns>
  public static ApiResult<T> Fail(string error)
  {
    return new ApiResult<T>
    {
      IsSuccess = false,
      Error = error,
      Data = default
    };
  }
}