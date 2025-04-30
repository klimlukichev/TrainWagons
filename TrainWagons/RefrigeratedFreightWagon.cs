namespace TrainWagons;
/// <summary>
/// Вагон с холодильником
/// </summary>
public class RefrigeratedFreightWagon : FreightWagon
{
  private double _temperature;
/// <summary>
/// Получение температуры
/// </summary>
/// <returns>Температура</returns>
  public double GetTemperature()
  {
    return _temperature;
  }
  /// <summary>
  /// Изменение температуры
  /// </summary>
  /// <param name="value">Температура</param>
  /// <exception cref="ArgumentException">Неправильный диапазон температуры</exception>
  public void SetTemperature(double value)
  {
    if (value < -50 || value > 50)
      throw new ArgumentException("Температура должна быть в диапазоне от -50 до +50 градусов.");
    _temperature = value;
    Console.WriteLine($"Температура в вагоне №{this.GetNumber()} установлена на {value} градусов.");
  }
  /// <summary>
  /// Вывод информации о вагоне (температура)
  /// </summary>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Температура: {this.GetTemperature()} градусов");
  }
  /// <summary>
  /// Конструктр
  /// </summary>
  /// <param name="number">Номер</param>
  /// <param name="weight">Вес</param>
  /// <param name="type">Тип</param>
  /// <param name="capacity">Вместимость</param>
  /// <param name="temperature">Температура</param>
  public RefrigeratedFreightWagon(int number, double weight, string type, double capacity, double temperature)
    : base(number, weight, type, capacity)
  {
    this.SetTemperature(temperature);
  }
}