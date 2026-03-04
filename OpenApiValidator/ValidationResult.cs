namespace OpenApiValidator;

/// <summary>
/// Результат валидации.
/// </summary>
public class ValidationResult
{
    #region Объявление свойств класса

    /// <summary>
    /// Флаг успешности валидации.
    /// </summary>
    public bool IsValid { get; }

    /// <summary>
    /// Сообщение об ошибке (если есть).
    /// </summary>
    public string? ErrorMessage { get; }

    #endregion

    #region Объявление конструкторов

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="parIsValid">Валиден ли параметр.</param>
    /// <param name="parErrorMessage">Сообщение об ошибке, если параметр не валиден.</param>
    private ValidationResult(bool parIsValid, string? parErrorMessage)
    {
        IsValid = parIsValid;
        ErrorMessage = parErrorMessage;
    }

    #endregion

    #region Объявление методов и обработчиков событий

    /// <summary>
    /// Создаёт успешный результат проверки.
    /// </summary>
    public static ValidationResult Success() => new ValidationResult(true, null);

    /// <summary>
    /// Создаёт результат проверки с ошибкой.
    /// </summary>
    /// <param name="parMessage">Описание ошибки.</param>
    public static ValidationResult Error(string parMessage) => new ValidationResult(false, parMessage);

    #endregion
}