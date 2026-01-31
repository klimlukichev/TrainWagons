using TrainWagons.Factory;

namespace TrainWagons.Factory.Method;

/// <summary>
/// Интерфейс для создания фабрик, производящих вагоны.
/// </summary>
public interface IFactoryMethod
{
  /// <summary>
  /// Создает фабрику.
  /// </summary>
  /// <returns>Фабрика, реализующая интерфейс IFactory.</returns>
  Task<IFactory> CreateFactoryAsync();
}
