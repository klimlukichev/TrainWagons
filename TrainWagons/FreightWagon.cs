namespace TrainWagons;
/// <summary>
/// Грузовой вагон
/// </summary>
public class FreightWagon : Wagon
{
  /// <summary>
  /// Вместимость.
  /// </summary>
  private double _capacity;
  /// <summary>
  /// Получение вместимости
  /// </summary>
  /// <returns>Вместимость</returns>
  public double GetCapacity()
  {
    return _capacity;
  }
  /// <summary>
  /// Изменение вместимости
  /// </summary>
  /// <param name="value">Вместимость</param>
  /// <exception cref="ArgumentException">Отрицательная грузоподъемность</exception>
  public void SetCapacity(double value)
  {
    if (value <= 0)
      throw new ArgumentException("Грузоподъемность должна быть положительным числом.");
    _capacity = value;
  }
  /// <summary>
  /// Вывод информации о вагоне (вместимость)
  /// </summary>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Грузоподъемность: {this.GetCapacity()} тонн");
  }
  /// <summary>
  /// Загрузка вагона
  /// </summary>
  /// <param name="cargoWeight">Вес груза</param>
  /// <exception cref="ArgumentException"></exception>
  public void LoadCargo(double cargoWeight)
  {
    if (cargoWeight <= 0)
      throw new ArgumentException("Вес груза должен быть положительным числом.");
    if (cargoWeight > this.GetCapacity())
      throw new ArgumentException("Груз слишком тяжелый для этого вагона.");
    Console.WriteLine($"Груз весом {cargoWeight} тонн загружен в вагон №{this.GetNumber()}.");
  }
  /// <summary>
  /// Конструктор
  /// </summary>
  /// <param name="number">Номер</param>
  /// <param name="weight">Вес</param>
  /// <param name="type">Тип</param>
  /// <param name="capacity">Вместимость</param>
  public FreightWagon(int number, double weight, string type, double capacity)
    : base(number, weight, type)
  {
    this.SetCapacity(capacity);
  }
/// <summary>
/// Пустой конструктор
/// </summary>
  public FreightWagon()
  {
    
  }
  
  
}