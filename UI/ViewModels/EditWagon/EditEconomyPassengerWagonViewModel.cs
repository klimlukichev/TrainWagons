using System.Reactive;
using ReactiveUI;
using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования эконом пассажирского вагона
/// </summary>
public class EditEconomyPassengerWagonViewModel : ViewModelBase
{
  #region Поля класса

  /// <summary>
  /// Режим открытия модального окна редактирования вагона
  /// </summary>
  private readonly EditMode _mode;

  #endregion

  #region Свойства класса

  /// <summary>
  /// Редактируемый эконом пассажирский вагон
  /// </summary>
  public EconomyPassengerWagon Editable { get; }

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
  public ReactiveCommand<Unit, EconomyPassengerWagon> ConfirmCommand { get; }

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public EditEconomyPassengerWagonViewModel() : this(null, EditMode.InitializePrototype) { }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditEconomyPassengerWagonViewModel(EconomyPassengerWagon? wagon, EditMode mode)
  {
    Editable = (EconomyPassengerWagon?)wagon?.Clone() ?? new EconomyPassengerWagon();

    _mode = mode;

    Title = mode switch
    {
      EditMode.Create => "Создание нового эконом пассажирского вагона",
      EditMode.Edit => "Редактирование эконом пассажирского вагона",
      EditMode.InitializePrototype => "Инициализация прототипа эконом пассажирского вагона",
      EditMode.Delete => "Подтверждение удаления эконом пассажирского вагона",
      _ => "Неизвестный режим"
    };

    ConfirmCommand = ReactiveCommand.Create(() => Editable);
  }

  #endregion
}
