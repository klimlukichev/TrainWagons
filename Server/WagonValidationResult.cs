namespace Server;

/// <summary>
/// Результат проверки данных вагона.
/// </summary>
public class WagonValidationResult
{
    /// <summary>
    /// Признак успешной валидации.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Список сообщений об ошибках.
    /// </summary>
    public List<string> ErrorMessages { get; init; } = [];
}