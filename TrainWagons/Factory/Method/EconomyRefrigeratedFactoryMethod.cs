using TrainWagons.Factory.Abstract;

namespace TrainWagons.Factory.Method;

/// <summary>
/// Фабричный метод для создания эконом фабрики
/// </summary>
public class EconomyRefrigeratedFactoryMethod : IFactoryMethod
{
    /// <summary>
    /// Создает фабрику эконом вагонов
    /// </summary>
    public Task<IFactory> CreateFactoryAsync()
    {
        return Task.FromResult<IFactory>(new EconomyRefrigeratedFactory());
    }
}