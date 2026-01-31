using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Общий класс вагона
/// </summary>
public partial class Wagon : ObservableObject, ICloneable
{
  #region Поля класса

  /// <summary>
  /// Номер
  /// </summary>
  [ObservableProperty]
  private int _number;

  /// <summary>
  /// Вес
  /// </summary>
  [ObservableProperty]
  private double _weight;

  #endregion

  #region Свойства класса

  /// <summary>
  /// Строковое представление типа объекта
  /// </summary>
  public virtual string TypeName => GetType().Name;

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public Wagon()
  {
    _number = 0;
    _weight = 0.0;
  }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="number">Номер вагона</param>
  /// <param name="weight">Вес вагона</param>
  public Wagon(int number, double weight)
  {
    if (number <= 0)
      throw new ArgumentException("Номер вагона должен быть положительным числом.");
    if (weight <= 0)
      throw new ArgumentException("Вес вагона должен быть положительным числом.");

    _number = number;
    _weight = weight;
  }

  /// <summary>
  /// Конструктор копирования
  /// </summary>
  /// <param name="other">Другой объект Wagon для копирования</param>
  public Wagon(Wagon other)
  {
    ArgumentNullException.ThrowIfNull(other);
    _number = other.Number;
    _weight = other.Weight;
  }

  #endregion

  #region Методы

  /// <summary>
  /// Аналог оператора присваивания
  /// </summary>
  /// <param name="other">Другой вагон</param>
  public virtual void AssignFrom(Wagon other)
  {
    ArgumentNullException.ThrowIfNull(other);
    Number = other.Number;
    Weight = other.Weight;
  }

  /// <summary>
  /// Клонирование объекта
  /// </summary>
  /// <returns>Клон объекта Wagon</returns>
  public virtual object Clone()
  {
    return new Wagon(this);
  }

  /// <summary>
  /// Вывод информации о вагоне
  /// </summary>
  public virtual void DisplayInfo()
  {
    Console.WriteLine($"Вагон №{Number}, Вес: {Weight} тонн, Тип: {TypeName}");
  }

  #endregion
}
