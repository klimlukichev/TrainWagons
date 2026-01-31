using System.Reactive;
using ReactiveUI;
using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования грузового вагона с холодильником
/// </summary>
public class EditRefrigeratedFreightWagonViewModel : ViewModelBase
{
  #region Поля класса

  /// <summary>
  /// Режим открытия модального окна редактирования вагона
  /// </summary>
  private readonly EditMode _mode;

  #endregion

  #region Свойства класса

  /// <summary>
  /// Редактируемый грузовой вагон с холодильником
  /// </summary>
  public RefrigeratedFreightWagon Editable { get; }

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
  public ReactiveCommand<Unit, RefrigeratedFreightWagon> ConfirmCommand { get; }

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public EditRefrigeratedFreightWagonViewModel() : this(null, EditMode.InitializePrototype) { }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditRefrigeratedFreightWagonViewModel(RefrigeratedFreightWagon? wagon, EditMode mode)
  {
    Editable = (RefrigeratedFreightWagon?)wagon?.Clone() ?? new RefrigeratedFreightWagon();

    _mode = mode;

    Title = mode switch
    {
      EditMode.Create => "Создание нового грузового вагона с холодильником",
      EditMode.Edit => "Редактирование грузового вагона с холодильником",
      EditMode.InitializePrototype => "Инициализация прототипа грузового вагона с холодильником",
      EditMode.Delete => "Подтверждение удаления грузового вагона с холодильником",
      _ => "Неизвестный режим"
    };

    ConfirmCommand = ReactiveCommand.Create(() => Editable);
  }

  #endregion
}
