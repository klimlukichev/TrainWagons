namespace TrainWagons;
/// <summary>
/// Грузовой вагон для жидкости
/// </summary>
public class TankFreightWagon : FreightWagon
{
  private string _liquidType;
/// <summary>
/// Получение типа жидкости
/// </summary>
/// <returns>Тип жидкости</returns>
  public string GetLiquidType()
  {
    return _liquidType;
  }
  /// <summary>
  /// Изменение типа жидкости
  /// </summary>
  /// <param name="value">Тип жидкости</param>
  /// <returns></returns>
  /// <exception cref="ArgumentException">Пустая строка</exception>
  public void SetLiquidType(string value)
  {
    if (string.IsNullOrWhiteSpace(value))
      throw new ArgumentException("Тип жидкости не может быть пустым.");
    _liquidType = value;
  }
  /// <summary>
  /// Заполнение цистерны вагона
  /// <param name="volume">Объем заполнения</param>
  /// </summary>
  /// <returns></returns>
  public void FillTank(double volume)
  {
    if (volume <= 0)
      throw new ArgumentException("Объем должен быть положительным числом.");
    Console.WriteLine($"Цистерна вагона №{this.GetNumber()} заполнена на {volume} литров {this.GetLiquidType()}.");
  }
  /// <summary>
  /// Вывод информации о вагоне (тип жидкости)
  /// </summary>
  /// <returns></returns>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Тип жидкости: {this.GetLiquidType()}");
  }
}