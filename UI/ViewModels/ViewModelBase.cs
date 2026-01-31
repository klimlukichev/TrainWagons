using ReactiveUI;

namespace UI.ViewModels;

/// <summary>
/// Базовый класс для всех ViewModel, предоставляющий функциональность отслеживания изменений свойств.
/// </summary>
public class ViewModelBase : ReactiveObject
{
  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию.
  /// </summary>
  public ViewModelBase()
  {
  }

  #endregion
}
