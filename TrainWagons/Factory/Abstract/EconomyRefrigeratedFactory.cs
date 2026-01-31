namespace TrainWagons.Factory.Abstract;

/// <summary>
/// Фабрика для создания эконом вагонов
/// </summary>
public class EconomyRefrigeratedFactory : AbstractFactory
{
    /// <summary>
    /// Создает пассажирский вагон эконом класса
    /// </summary>
    public override PassengerWagon CreatePassengerWagon()
    {
        return new EconomyPassengerWagon();
    }

    /// <summary>
    /// Создает грузовой вагон с холодильником
    /// </summary>
    public override FreightWagon CreateFreightWagon()
    {
        return new RefrigeratedFreightWagon();
    }
}