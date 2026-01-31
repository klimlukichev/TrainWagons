namespace TrainWagons.Factory.Abstract;

/// <summary>
/// Абстрактная фабрика для создания вагонов
/// </summary>
public abstract class AbstractFactory : IFactory
{
  /// <summary>
  /// Создает пассажирский вагон
  /// </summary>
  public abstract PassengerWagon CreatePassengerWagon();

  /// <summary>
  /// Создает грузовой вагон
  /// </summary>
  public abstract FreightWagon CreateFreightWagon();
}
