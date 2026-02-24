using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Грузовой вагон для жидкости
/// </summary>
public partial class TankFreightWagon : FreightWagon
{
  #region Поля класса

  /// <summary>
  /// Тип жидкости
  /// </summary>
  [ObservableProperty]
  [Required]
  [StringLength(100)]
  private string _liquidType;

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public TankFreightWagon() : base()
  {
    _liquidType = string.Empty;
  }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="number">Номер вагона</param>
  /// <param name="weight">Вес вагона</param>
  /// <param name="capacity">Грузоподъемность</param>
  /// <param name="liquidType">Тип жидкости</param>
  public TankFreightWagon(int number, double weight, double capacity, string liquidType)
      : base(number, weight, capacity)
  {
    if (string.IsNullOrWhiteSpace(liquidType))
      throw new ArgumentException("Тип жидкости не может быть пустым.");

    _liquidType = liquidType;
  }

  /// <summary>
  /// Конструктор копирования
  /// </summary>
  /// <param name="other">Другой объект TankFreightWagon для копирования</param>
  public TankFreightWagon(TankFreightWagon other) : base(other)
  {
    ArgumentNullException.ThrowIfNull(other);
    _liquidType = other.LiquidType;
  }

  #endregion

  #region Методы

  /// <summary>
  /// Аналог оператора присваивания
  /// </summary>
  /// <param name="other">Другой вагон-цистерна</param>
  public override void AssignFrom(Wagon other)
  {
    base.AssignFrom(other);
    if (other is TankFreightWagon tankWagon)
    {
      LiquidType = tankWagon.LiquidType;
    }
  }

  /// <summary>
  /// Клонирование объекта
  /// </summary>
  /// <returns>Клон объекта TankFreightWagon</returns>
  public override object Clone()
  {
    return new TankFreightWagon(this);
  }

  /// <summary>
  /// Заполнение цистерны вагона
  /// </summary>
  /// <param name="volume">Объем заполнения</param>
  /// <exception cref="ArgumentException">Выбрасывается при некорректном объеме</exception>
  public void FillTank(double volume)
  {
    if (volume <= 0)
      throw new ArgumentException("Объем должен быть положительным числом.");
    Console.WriteLine($"Цистерна вагона №{Number} заполнена на {volume} литров {LiquidType}.");
  }

  /// <summary>
  /// Вывод информации о вагоне
  /// </summary>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Тип жидкости: {LiquidType}");
  }

  #endregion
}
