using System;
using System.Threading;

namespace UI.Services;

/// <summary>
/// Статический класс для структурированного логирования действий на клиенте.
/// </summary>
public static class UiLogger
{
  #region Объявление полей класса

  /// <summary>
  /// Объект блокировки для синхронизации вывода.
  /// </summary>
  private static readonly Lock Lock = new();

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Логирует действие пользователя (нажатие кнопки, выбор элемента).
  /// </summary>
  /// <param name="parAction">Название действия.</param>
  /// <param name="parDetails">Детали.</param>
  public static void LogUserAction(string parAction, string parDetails)
  {
    WriteColored($"👤 USER     | [{parAction}] {parDetails}", ConsoleColor.Cyan);
  }

  /// <summary>
  /// Логирует исходящий API запрос.
  /// </summary>
  /// <param name="parMethod">HTTP метод.</param>
  /// <param name="parUrl">URL запроса.</param>
  public static void LogApiRequest(string parMethod, string parUrl)
  {
    WriteColored($"🌐 API REQ  | {parMethod} {parUrl}", ConsoleColor.Blue);
  }

  /// <summary>
  /// Логирует успешный ответ от API.
  /// </summary>
  /// <param name="parDetails">Детали ответа.</param>
  public static void LogApiSuccess(string parDetails)
  {
    WriteColored($"✅ API OK   | {parDetails}", ConsoleColor.Green);
  }

  /// <summary>
  /// Логирует ошибку API.
  /// </summary>
  /// <param name="parError">Текст ошибки.</param>
  public static void LogApiError(string parError)
  {
    WriteColored($"❌ API ERR  | {parError}", ConsoleColor.Red);
  }

  /// <summary>
  /// Логирует предупреждение системы.
  /// </summary>
  /// <param name="parMessage">Сообщение.</param>
  public static void LogWarning(string parMessage)
  {
    WriteColored($"⚠️ WARNING  | {parMessage}", ConsoleColor.Yellow);
  }

  /// <summary>
  /// Логирует общую информацию.
  /// </summary>
  /// <param name="parMessage">Сообщение.</param>
  public static void LogInfo(string parMessage)
  {
    WriteColored($"ℹ️ INFO     | {parMessage}", ConsoleColor.White);
  }

  /// <summary>
  /// Внутренний метод для записи цветного текста.
  /// </summary>
  /// <param name="parText">Текст.</param>
  /// <param name="parColor">Цвет.</param>
  private static void WriteColored(string parText, ConsoleColor parColor)
  {
    lock (Lock)
    {
      var original = Console.ForegroundColor;
      Console.ForegroundColor = ConsoleColor.DarkGray;
      Console.Write($"[{DateTime.Now:HH:mm:ss}] ");
      Console.ForegroundColor = parColor;
      Console.WriteLine(parText);
      Console.ForegroundColor = original;
    }
  }

  #endregion
}