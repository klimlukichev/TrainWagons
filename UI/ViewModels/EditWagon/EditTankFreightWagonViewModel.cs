using System.Reactive;
using ReactiveUI;
using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования цистерны
/// </summary>
public class EditTankFreightWagonViewModel : ViewModelBase
{
  #region Поля класса

  /// <summary>
  /// Режим открытия модального окна редактирования вагона
  /// </summary>
  private readonly EditMode _mode;

  #endregion

  #region Свойства класса

  /// <summary>
  /// Редактируемая цистерна
  /// </summary>
  public TankFreightWagon Editable { get; }

  /// <summary>
  /// Флаг, определяющий, доступна ли форма для редактирования
  /// </summary>
  public bool IsReadOnly => _mode == EditMode.Delete;

  /// <summary>
  /// Заголовок формы в зависимости от режима работы
  /// </summary>
  public string Title { get; }

  #endregion

  #region Команды

  /// <summary>
  /// Команда подтверждения редактирования
  /// </summary>
  public ReactiveCommand<Unit, TankFreightWagon> ConfirmCommand { get; }

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public EditTankFreightWagonViewModel() : this(null, EditMode.InitializePrototype) { }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditTankFreightWagonViewModel(TankFreightWagon? wagon, EditMode mode)
  {
    Editable = (TankFreightWagon?)wagon?.Clone() ?? new TankFreightWagon();

    _mode = mode;

    Title = mode switch
    {
      EditMode.Create => "Создание новой цистерны",
      EditMode.Edit => "Редактирование цистерны",
      EditMode.InitializePrototype => "Инициализация прототипа цистерны",
      EditMode.Delete => "Подтверждение удаления цистерны",
      _ => "Неизвестный режим"
    };

    ConfirmCommand = ReactiveCommand.Create(() => Editable);
  }

  #endregion
}
