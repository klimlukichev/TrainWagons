using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Общий класс вагона
/// </summary>
public partial class Wagon : ObservableValidator, ICloneable
{
  #region Поля класса

  /// <summary>
  /// Идентификатор вагона, назначается сервером.
  /// </summary>
  [ObservableProperty]
  [Range(0, int.MaxValue)]
  private int _id;

  /// <summary>
  /// Номер
  /// </summary>
  [ObservableProperty]
  [Required]
  [Range(1, 10000000)]
  private int _number;

  /// <summary>
  /// Вес
  /// </summary>
  [ObservableProperty]
  [Required]
  [Range(0.1, 100000)]
  private double _weight;

  #endregion

  #region Свойства класса

  /// <summary>
  /// Имя фактического типа для сериализации/десериализации.
  /// </summary>
  [Required]
  [JsonPropertyName("typeName")]
  public virtual string TypeName => GetType().Name;

  /// <summary>
  /// Отображаемое название типа.
  /// </summary>
  [JsonIgnore]
  public string WagonTypeName => TypeName;

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public Wagon()
  {
    _id = 0;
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

    _id = 0;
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
    _id = other.Id;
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
    Id = other.Id;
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
