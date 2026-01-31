using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Премиум пассажирский вагон
/// </summary>
public partial class LuxPassengerWagon : PassengerWagon
{
  #region Поля класса

  /// <summary>
  /// Иммет ли отдельные отсеки
  /// </summary>
  [ObservableProperty]
  private bool _hasPrivateCompartments;

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию
  /// </summary>
  public LuxPassengerWagon() : base()
  {
    _hasPrivateCompartments = false;
  }

  /// <summary>
  /// Конструктор с параметрами
  /// </summary>
  /// <param name="number">Номер вагона</param>
  /// <param name="weight">Вес вагона</param>
  /// <param name="seats">Количество мест</param>
  public LuxPassengerWagon(int number, double weight, int seats) : base(number, weight, seats)
  {
    _hasPrivateCompartments = false;
  }

  /// <summary>
  /// Конструктор копирования
  /// </summary>
  /// <param name="other">Другой объект LuxPassengerWagon для копирования</param>
  public LuxPassengerWagon(LuxPassengerWagon other) : base(other)
  {
    ArgumentNullException.ThrowIfNull(other);
    _hasPrivateCompartments = other.HasPrivateCompartments;
  }

  #endregion

  #region Методы

  /// <summary>
  /// Аналог оператора присваивания
  /// </summary>
  /// <param name="other">Другой премиум пассажирский вагон</param>
  public virtual void AssignFrom(LuxPassengerWagon other)
  {
    ArgumentNullException.ThrowIfNull(other);
    base.AssignFrom(other);
    HasPrivateCompartments = other.HasPrivateCompartments;
  }

  /// <summary>
  /// Клонирование объекта
  /// </summary>
  /// <returns>Клон объекта LuxPassengerWagon</returns>
  public override object Clone()
  {
    return new LuxPassengerWagon(this);
  }

  /// <summary>
  /// Предложение услуги комфорта
  /// </summary>
  /// <param name="service">Услуга</param>
  /// <exception cref="ArgumentException">Выбрасывается при пустой услуге</exception>
  public void OfferComfortService(string service)
  {
    if (string.IsNullOrWhiteSpace(service))
      throw new ArgumentException("Услуга не может быть пустой.");
    Console.WriteLine($"Услуга '{service}' предложена в вагоне №{Number}.");
  }

  /// <summary>
  /// Вывод информации о вагоне
  /// </summary>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Наличие отдельных купе: {(HasPrivateCompartments ? "Да" : "Нет")}");
  }

  #endregion
}
