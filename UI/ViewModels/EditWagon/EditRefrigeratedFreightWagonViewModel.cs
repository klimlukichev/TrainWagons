using System.Collections.Generic;
using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// ViewModel для редактирования грузового вагона с холодильником
/// </summary>
public class EditRefrigeratedFreightWagonViewModel : EditWagonViewModelBase<RefrigeratedFreightWagon>
{
  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="wagon">Редактируемый вагон</param>
  /// <param name="mode">Режим редактирования</param>
  public EditRefrigeratedFreightWagonViewModel(RefrigeratedFreightWagon? wagon, EditMode mode)
    : base(wagon, mode)
  {
  }

  /// <summary>
  /// Валидация отключена для демонстрации серверной валидации.
  /// </summary>
  protected override List<string> ValidateWagon()
  {
    return [];
  }

  /// <summary>
  /// Текстовое имя типа.
  /// </summary>
  protected override string TypeDisplayName => "грузового вагона с холодильником";

  /// <summary>
  /// Создаёт новый экземпляр.
  /// </summary>
  protected override RefrigeratedFreightWagon CreateNewInstance()
  {
    return new RefrigeratedFreightWagon();
  }
}