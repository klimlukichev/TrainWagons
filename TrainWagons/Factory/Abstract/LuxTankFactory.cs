namespace TrainWagons.Factory.Abstract;

/// <summary>
/// Фабрика для создания люкс вагонов
/// </summary>
public class LuxTankFactory : AbstractFactory
{
    /// <summary>
    /// Создает пассажирский вагон люкс класса
    /// </summary>
    public override PassengerWagon CreatePassengerWagon()
    {
        return new LuxPassengerWagon();
    }

    /// <summary>
    /// Создает грузовой вагон-цистерну
    /// </summary>
    public override FreightWagon CreateFreightWagon()
    {
        return new TankFreightWagon();
    }
}