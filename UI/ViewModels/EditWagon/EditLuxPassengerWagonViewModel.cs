using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования люкс пассажирского вагона
/// </summary>
public class EditLuxPassengerWagonViewModel : EditWagonViewModelBase<LuxPassengerWagon>
{
  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditLuxPassengerWagonViewModel(LuxPassengerWagon? wagon, EditMode mode)
    : base(wagon, mode)
  {
  }

  /// <summary>
  /// Текстовое имя типа.
  /// </summary>
  protected override string TypeDisplayName => "люкс пассажирского вагона";

  /// <summary>
  /// Создаёт новый экземпляр.
  /// </summary>
  protected override LuxPassengerWagon CreateNewInstance()
  {
    return new LuxPassengerWagon();
  }
}