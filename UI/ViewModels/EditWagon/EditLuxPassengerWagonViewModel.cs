using System.Reactive;
using ReactiveUI;
using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования люкс пассажирского вагона
/// </summary>
public class EditLuxPassengerWagonViewModel : ViewModelBase
{
  #region Поля класса

  /// <summary>
  /// Режим открытия модального окна редактирования вагона
  /// </summary>
  private readonly EditMode _mode;

  #endregion

  #region Свойства класса

  /// <summary>
  /// Редактируемый люкс пассажирский вагон
  /// </summary>
  public LuxPassengerWagon Editable { get; }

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
  public ReactiveCommand<Unit, LuxPassengerWagon> ConfirmCommand { get; }

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public EditLuxPassengerWagonViewModel() : this(null, EditMode.InitializePrototype) { }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditLuxPassengerWagonViewModel(LuxPassengerWagon? wagon, EditMode mode)
  {
    Editable = (LuxPassengerWagon?)wagon?.Clone() ?? new LuxPassengerWagon();

    _mode = mode;

    Title = mode switch
    {
      EditMode.Create => "Создание нового люкс пассажирского вагона",
      EditMode.Edit => "Редактирование люкс пассажирского вагона",
      EditMode.InitializePrototype => "Инициализация прототипа люкс пассажирского вагона",
      EditMode.Delete => "Подтверждение удаления люкс пассажирского вагона",
      _ => "Неизвестный режим"
    };

    ConfirmCommand = ReactiveCommand.Create(() => Editable);
  }

  #endregion
}
