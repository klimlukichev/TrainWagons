using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования эконом пассажирского вагона
/// </summary>
public class EditEconomyPassengerWagonViewModel : EditWagonViewModelBase<EconomyPassengerWagon>
{
  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditEconomyPassengerWagonViewModel(EconomyPassengerWagon? wagon, EditMode mode)
    : base(wagon, mode)
  {
  }

  /// <summary>
  /// Текстовое имя типа.
  /// </summary>
  protected override string TypeDisplayName => "эконом пассажирского вагона";

  /// <summary>
  /// Создаёт новый экземпляр.
  /// </summary>
  protected override EconomyPassengerWagon CreateNewInstance()
  {
    return new EconomyPassengerWagon();
  }
}