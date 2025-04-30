namespace TrainWagons;
/// <summary>
/// Премиум пассажирский вагон
/// </summary>
public class LuxPassengerWagon : PassengerWagon
{
  /// <summary>
  /// Приватный отсек
  /// </summary>
  private bool _hasPrivateCompartments;
  /// <summary>
  /// Получить, есть ли приватный отсек
  /// </summary>
  /// <returns>Приватный отсек (bool) </returns>
  public bool GetHasPrivateCompartments ()
  {
    return _hasPrivateCompartments;
  }
  /// <summary>
  /// Изменение наличия приватного отсека
  /// </summary>
  /// <param name="value">Приватный отсек</param>
  public void SetHasPrivateCompartments (bool value)
  {
    _hasPrivateCompartments = value;
  }
  /// <summary>
  /// Предложение услуги комфорта
  /// </summary>
  /// <param name="service">Услуга</param>
  /// <exception cref="ArgumentException"></exception>
  public void OfferComfortService(string service)
  {
    if (string.IsNullOrWhiteSpace(service))
      throw new ArgumentException("Услуга не может быть пустой.");
    Console.WriteLine($"Услуга '{service}' предложена в вагоне №{this.GetHasPrivateCompartments()}.");
  }
/// <summary>
/// Вывод информации о вагоне (наличие отдельных купе)
/// </summary>
  public override void DisplayInfo()
  {
    base.DisplayInfo();
    Console.WriteLine($"Наличие отдельных купе: {this.GetHasPrivateCompartments()}");
  }
  /// <summary>
  /// Конструктор
  /// </summary>
  /// <param name="number">Номер</param>
  /// <param name="weight">Вес</param>
  /// <param name="type">Тип</param>
  /// <param name="seats">Место</param>
  /// <param name="hasPrivateCompartments">Отдельный отсек</param>
  public LuxPassengerWagon(int number, double weight, string type, int seats, bool hasPrivateCompartments)
    : base(number, weight, type, seats)
  {
    this.SetHasPrivateCompartments(hasPrivateCompartments);
  }
}