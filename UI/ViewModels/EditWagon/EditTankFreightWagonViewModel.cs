using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования цистерны
/// </summary>
public class EditTankFreightWagonViewModel : EditWagonViewModelBase<TankFreightWagon>
{
  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditTankFreightWagonViewModel(TankFreightWagon? wagon, EditMode mode)
    : base(wagon, mode)
  {
  }

  /// <summary>
  /// Текстовое имя типа.
  /// </summary>
  protected override string TypeDisplayName => "цистерны";

  /// <summary>
  /// Создаёт новый экземпляр.
  /// </summary>
  protected override TankFreightWagon CreateNewInstance()
  {
    return new TankFreightWagon();
  }
}