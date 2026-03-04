using System;

namespace Server;

/// <summary>
/// Статический класс для красивого и структурированного логирования действий сервера.
/// </summary>
public static class ServerLogger
{
  #region Объявление полей класса

  /// <summary>
  /// Объект блокировки для синхронизации вывода в консоль.
  /// </summary>
  private static readonly Lock Lock = new();

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Логирует входящий HTTP запрос.
  /// </summary>
  /// <param name="parMethod">HTTP метод (GET, POST и т.д.).</param>
  /// <param name="parPath">Путь запроса.</param>
  public static void LogRequest(string parMethod, string parPath)
  {
    WriteColored($"🚀 REQUEST  | {parMethod} {parPath}", ConsoleColor.Cyan);
  }

  /// <summary>
  /// Логирует исходящий HTTP ответ.
  /// </summary>
  /// <param name="parStatusCode">Код статуса ответа.</param>
  /// <param name="parElapsedMs">Затраченное время в миллисекундах.</param>
  public static void LogResponse(int parStatusCode, double parElapsedMs)
  {
    var color = parStatusCode is >= 200 and < 300 ? ConsoleColor.Green : ConsoleColor.Yellow;
    if (parStatusCode >= 400)
    {
      color = ConsoleColor.Red;
    }

    var icon = parStatusCode is >= 200 and < 300 ? "✅" : "⚠️";
    if (parStatusCode >= 400) icon = "❌";

    WriteColored($"{icon} RESPONSE | {parStatusCode} ({parElapsedMs:F2} ms)", color);
  }

  /// <summary>
  /// Логирует информационное сообщение (например, о запуске сервера).
  /// </summary>
  /// <param name="parMessage">Текст сообщения.</param>
  public static void LogInfo(string parMessage)
  {
    WriteColored($"ℹ️ INFO     | {parMessage}", ConsoleColor.White);
  }

  /// <summary>
  /// Логирует предупреждение или ошибку валидации.
  /// </summary>
  /// <param name="parMessage">Текст предупреждения.</param>
  public static void LogWarning(string parMessage)
  {
    WriteColored($"🔸 WARNING  | {parMessage}", ConsoleColor.DarkYellow);
  }

  /// <summary>
  /// Логирует серьезную ошибку или исключение.
  /// </summary>
  /// <param name="parMessage">Текст ошибки.</param>
  public static void LogError(string parMessage)
  {
    WriteColored($"🔥 ERROR    | {parMessage}", ConsoleColor.Red);
  }

  /// <summary>
  /// Логирует действия с базой данных (репозиторием).
  /// </summary>
  /// <param name="parAction">Действие (Create, Update, Delete).</param>
  /// <param name="parDetails">Детали операции.</param>
  public static void LogDatabase(string parAction, string parDetails)
  {
    WriteColored($"💾 DATABASE | [{parAction}] {parDetails}", ConsoleColor.Magenta);
  }

  /// <summary>
  /// Внутренний метод для записи цветного текста с блокировкой.
  /// </summary>
  /// <param name="parText">Текст для вывода.</param>
  /// <param name="parColor">Цвет текста.</param>
  private static void WriteColored(string parText, ConsoleColor parColor)
  {
    lock (Lock)
    {
      var originalColor = Console.ForegroundColor;
      Console.ForegroundColor = ConsoleColor.DarkGray;
      Console.Write($"[{DateTime.Now:HH:mm:ss}] ");
      Console.ForegroundColor = parColor;
      Console.WriteLine(parText);
      Console.ForegroundColor = originalColor;
    }
  }

  #endregion
}