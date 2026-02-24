using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Эконом пассажирский вагон
/// </summary>
public partial class EconomyPassengerWagon : PassengerWagon
{
    #region Поля класса

    /// <summary>
    /// Стоимость билета
    /// </summary>
    [ObservableProperty]
    [Range(0, 100000)]
    private double _ticketPrice;

    #endregion

    #region Конструкторы

    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public EconomyPassengerWagon() : base()
    {
        _ticketPrice = 0.0;
    }

    /// <summary>
    /// Конструктор с параметрами
    /// </summary>
    /// <param name="number">Номер вагона</param>
    /// <param name="weight">Вес вагона</param>
    /// <param name="seats">Количество мест</param>
    public EconomyPassengerWagon(int number, double weight, int seats) : base(number, weight, seats)
    {
        _ticketPrice = 0.0;
    }

    /// <summary>
    /// Конструктор копирования
    /// </summary>
    /// <param name="other">Другой объект EconomyPassengerWagon для копирования</param>
    public EconomyPassengerWagon(EconomyPassengerWagon other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);
        _ticketPrice = other.TicketPrice;
    }

    #endregion

    #region Методы

    /// <summary>
    /// Аналог оператора присваивания
    /// </summary>
    /// <param name="other">Другой эконом пассажирский вагон</param>
    public override void AssignFrom(Wagon other)
    {
        base.AssignFrom(other);
        if (other is EconomyPassengerWagon economyWagon)
        {
            TicketPrice = economyWagon.TicketPrice;
        }
    }

    /// <summary>
    /// Клонирование объекта
    /// </summary>
    /// <returns>Клон объекта EconomyPassengerWagon</returns>
    public override object Clone()
    {
        return new EconomyPassengerWagon(this);
    }

    /// <summary>
    /// Продажа билета
    /// </summary>
    /// <param name="seatNumber">Номер места</param>
    /// <exception cref="ArgumentException">Выбрасывается при некорректном номере места</exception>
    public void SellTicket(int seatNumber)
    {
        if (seatNumber <= 0 || seatNumber > Seats)
            throw new ArgumentException("Некорректный номер места.");
        Console.WriteLine($"Билет на место {seatNumber} продан за {TicketPrice} рублей в вагоне №{Number}.");
    }

    /// <summary>
    /// Вывод информации о вагоне
    /// </summary>
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Цена билета: {TicketPrice} рублей");
    }

    #endregion
}