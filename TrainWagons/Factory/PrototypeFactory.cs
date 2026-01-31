namespace TrainWagons.Factory;

/// <summary>
/// Фабрика прототипов для создания вагонов
/// </summary>
public class PrototypeFactory : IFactory
{
  /// <summary>
  /// Прототип пассажирского вагона
  /// </summary>
  private readonly PassengerWagon _passengerPrototype;
  /// <summary>
  /// Прототип грузового вагона
  /// </summary>
  private readonly FreightWagon _freightPrototype;

  /// <summary>
  /// Конструктор фабрики прототипов
  /// </summary>
  /// <param name="passengerPrototype">Прототип пассажирского вагона</param>
  /// <param name="freightPrototype">Прототип грузового вагона</param>
  public PrototypeFactory(PassengerWagon passengerPrototype, FreightWagon freightPrototype)
  {
    _passengerPrototype = passengerPrototype;
    _freightPrototype = freightPrototype;
  }

  /// <summary>
  /// Создает копию пассажирского вагона
  /// </summary>
  public PassengerWagon CreatePassengerWagon()
  {
    return (PassengerWagon)_passengerPrototype.Clone();
  }

  /// <summary>
  /// Создает копию грузового вагона
  /// </summary>
  public FreightWagon CreateFreightWagon()
  {
    return (FreightWagon)_freightPrototype.Clone();
  }
}
