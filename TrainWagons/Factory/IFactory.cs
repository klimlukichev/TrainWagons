namespace TrainWagons.Factory;

/// <summary>
/// Интерфейс для фабрик, создающих вагоны.
/// </summary>
public interface IFactory
{
  /// <summary>
  /// Создает пассажирский вагон.
  /// </summary>
  /// <returns>Объект типа PassengerWagon.</returns>
  PassengerWagon CreatePassengerWagon();

  /// <summary>
  /// Создает грузовой вагон.
  /// </summary>
  /// <returns>Объект типа FreightWagon.</returns>
  FreightWagon CreateFreightWagon();
}
