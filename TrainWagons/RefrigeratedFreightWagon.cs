using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Вагон с холодильником
/// </summary>
public partial class RefrigeratedFreightWagon : FreightWagon
{
  #region Поля класса

  /// <summary>
  /// Температура
  /// </summary>
  [ObservableProperty]
  [Range(-50, 50)]
  private double _temperature;

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public RefrigeratedFreightWagon() : base()
  {
    _temperature = 0.0;
  }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="number">Номер вагона</param>
  /// <param name="weight">Вес вагона</param>
  /// <param name="capacity">Вместимость</param>
  /// <param name="temperature">Температура</param>
  public RefrigeratedFreightWagon(int number, double weight, string type, double capacity, double temperature)
      : base(number, weight, capacity)
  {
    if (temperature < -50 || temperature > 50)
      throw new ArgumentException("Температура должна быть в диапазоне от -50 до +50 градусов.");
    _temperature = temperature;
  }

  /// <summary>
  /// Конструктор копирования
  /// </summary>
  /// <param name="other">Другой объект RefrigeratedFreightWagon для копирования</param>
  public RefrigeratedFreightWagon(RefrigeratedFreightWagon other) : base(other)
  {
    ArgumentNullException.ThrowIfNull(other);
    _temperature = other.Temperature;
  }

  #endregion

  #region Методы

  /// <summary>
  /// Аналог оператора присваивания
  /// </summary>
  /// <param name="other">Другой вагон с холодильником</param>
  public override void AssignFrom(Wagon other)
  {
    base.AssignFrom(other);
    if (other is RefrigeratedFreightWagon refrigeratedWagon)
    {
      Temperature = refrigeratedWagon.Temperature;
    }
  }

  /// <summary>
  /// Клонирование объекта
  /// </summary>
  /// <returns>Клон объекта RefrigeratedFreightWagon</returns>
  public override object Clone()
  {
    return new RefrigeratedFreightWagon(this);
  }

  /// <summary>
  /// Вывод информации о вагоне с холодильником
  /// </summary>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Температура: {Temperature}°C");
  }

  #endregion
}
