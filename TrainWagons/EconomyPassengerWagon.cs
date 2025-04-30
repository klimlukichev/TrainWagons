namespace TrainWagons;
/// <summary>
/// Экономный пассажирский вагон
/// </summary>
public class EconomyPassengerWagon : PassengerWagon
{
  /// <summary>
  /// Цена билета
  /// </summary>
  private double _ticketPrice;
  /// <summary>
  /// Получение цены билета
  /// </summary>
  /// <returns>Цена билета</returns>
  public double GetTicketPrice()
  {
    return _ticketPrice;
  }
  /// <summary>
  /// Изменение цены билета
  /// </summary>
  /// <param name="value">Цена билета</param>
  /// <exception cref="ArgumentException">Отрицательная цена билета</exception>
  public void SetTicketPrice(double value)
  {
    if (value <= 0)
      throw new ArgumentException("Цена билета должна быть положительной.");
    _ticketPrice = value;
  }
  /// <summary>
  /// Продажа билета
  /// </summary>
  /// <param name="seatNumber">Номер места</param>
  /// <exception cref="ArgumentException">Некорректный номер места</exception>
  public void SellTicket(int seatNumber)
  {
    if (seatNumber <= 0 || seatNumber > this.GetSeats())
        throw new ArgumentException("Некорректный номер места.");
    Console.WriteLine($"Билет на место {seatNumber} продан за {this.GetTicketPrice()} рублей в вагоне №{this.GetNumber()}.");
  }
  /// <summary>
  /// Вывод информации о вагоне (цена билета)
  /// </summary>
  public override void DisplayInfo()
  {
      base.DisplayInfo();
      Console.WriteLine($"Цена билета: {this.GetTicketPrice()} рублей");
  }
  /// <summary>
  /// Конструктор
  /// </summary>
  /// <param name="number">Номер</param>
  /// <param name="weight">Вес</param>
  /// <param name="type">Тип</param>
  /// <param name="seats">Место</param>
  /// <param name="ticketPrice">Цена билета</param>
  public EconomyPassengerWagon(int number, double weight, string type, int seats, double ticketPrice)
    : base(number, weight, type, seats)
  {
    this.SetTicketPrice(ticketPrice);
  }
}