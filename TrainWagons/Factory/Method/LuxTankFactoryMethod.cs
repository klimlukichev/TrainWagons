using TrainWagons.Factory.Abstract;

namespace TrainWagons.Factory.Method;

/// <summary>
/// Фабричный метод для создания люкс фабрики
/// </summary>
public class LuxTankFactoryMethod : IFactoryMethod
{
    /// <summary>
    /// Создает фабрику люкс вагонов
    /// </summary>
    public Task<IFactory> CreateFactoryAsync()
    {
        return Task.FromResult<IFactory>(new LuxTankFactory());
    }
}