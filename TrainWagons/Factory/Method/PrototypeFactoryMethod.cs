namespace TrainWagons.Factory.Method;

/// <summary>
/// Фабричный метод для создания фабрики прототипов
/// </summary>
public class PrototypeFactoryMethod : IFactoryMethod
{
  /// <summary>
  /// Функция обратного вызова для получения прототипов вагонов
  /// </summary>
  private readonly Func<Task<(PassengerWagon, FreightWagon)>> _getPrototypesAsync;

  /// <summary>
  /// Конструктор фабричного метода прототипов
  /// </summary>
  /// <param name="getPrototypesAsync">Функция обратного вызова для получения прототипов вагонов</param>
  public PrototypeFactoryMethod(Func<Task<(PassengerWagon, FreightWagon)>> getPrototypesAsync)
  {
    _getPrototypesAsync = getPrototypesAsync;
  }

  /// <summary>
  /// Создает фабрику прототипов
  /// </summary>
  /// <returns>Фабрика, реализующая интерфейс IFactory.</returns>
  public async Task<IFactory> CreateFactoryAsync()
  {
    var (passenger, freight) = await _getPrototypesAsync();
    return new PrototypeFactory(passenger, freight);
  }
}
