using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace UI.Converters;

/// <summary>
/// Инвертирует булево значение.
/// </summary>
public sealed class InverseBoolConverter : IValueConverter
{
  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Конвертирует значение.
  /// </summary>
  /// <param name="parValue">Значение.</param>
  /// <param name="parTargetType">Целевой тип.</param>
  /// <param name="parParameter">Параметр.</param>
  /// <param name="parCulture">Культура.</param>
  /// <returns>Результат конвертации.</returns>
  public object Convert(object? parValue, Type parTargetType, object? parParameter, CultureInfo parCulture)
  {
    if (parValue is bool boolValue && parTargetType.IsAssignableTo(typeof(bool)))
    {
      return !boolValue;
    }

    return new BindingNotification(new InvalidCastException(), BindingErrorType.Error);
  }

  /// <summary>
  /// Обратная конвертация.
  /// </summary>
  /// <param name="parValue">Значение.</param>
  /// <param name="parTargetType">Целевой тип.</param>
  /// <param name="parParameter">Параметр.</param>
  /// <param name="parCulture">Культура.</param>
  /// <returns>Результат обратной конвертации.</returns>
  public object ConvertBack(object? parValue, Type parTargetType, object? parParameter, CultureInfo parCulture)
  {
    if (parValue is bool boolValue && parTargetType.IsAssignableTo(typeof(bool)))
    {
      return !boolValue;
    }

    return new BindingNotification(new InvalidCastException(), BindingErrorType.Error);
  }

  #endregion
}