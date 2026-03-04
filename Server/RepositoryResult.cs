namespace Server;

/// <summary>
/// Результат операции репозитория, содержащий данные или ошибки.
/// </summary>
/// <typeparam name="T">Тип возвращаемых данных.</typeparam>
public class RepositoryResult<T>
{
    /// <summary>
    /// Указывает, была ли операция успешной.
    /// </summary>
    public bool IsSuccess { get; set; }
    /// <summary>
    /// Данные, возвращаемые в случае успеха.
    /// </summary>
    public T? Data { get; set; }
    /// <summary>
    /// Список сообщений об ошибках в случае неудачи.
    /// </summary>
    public List<string> Errors { get; set; } = [];
    /// <summary>
    /// Указывает, является ли ошибка системной.
    /// </summary>
    public bool IsSystemError { get; set; }

    /// <summary>
    /// Создает успешный результат операции.
    /// </summary>
    /// <param name="data">Возвращаемые данные.</param>
    /// <returns>Экземпляр <see cref="RepositoryResult{T}"/>, представляющий успех.</returns>
    public static RepositoryResult<T> Success(T data) => new() { IsSuccess = true, Data = data };
    
    /// <summary>
    /// Создает неуспешный результат операции с одной ошибкой.
    /// </summary>
    /// <param name="error">Сообщение об ошибке.</param>
    /// <param name="isSystemError">Является ли ошибка системной.</param>
    /// <returns>Экземпляр <see cref="RepositoryResult{T}"/>, представляющий неудачу.</returns>
    public static RepositoryResult<T> Failure(string error, bool isSystemError = false) 
        => new() { IsSuccess = false, Errors = [error], IsSystemError = isSystemError };

    /// <summary>
    /// Создает неуспешный результат операции со списком ошибок.
    /// </summary>
    /// <param name="errors">Список сообщений об ошибках.</param>
    /// <param name="isSystemError">Является ли ошибка системной.</param>
    /// <returns>Экземпляр <see cref="RepositoryResult{T}"/>, представляющий неудачу.</returns>
    public static RepositoryResult<T> Failure(List<string> errors, bool isSystemError = false) 
        => new() { IsSuccess = false, Errors = errors, IsSystemError = isSystemError };
}