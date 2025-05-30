using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Представляет пассажирский вагон, наследующий от базового класса <see cref="Wagon"/>.
/// Содержит информацию о количестве мест и позволяет бронировать места.
/// </summary>
public partial class PassengerWagon : Wagon
{
    #region Поля класса

    [ObservableProperty]
    private int _seats;

    #endregion

    #region Конструкторы

    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public PassengerWagon() : base()
    {
        _seats = 0;
    }

    /// <summary>
    /// Конструктор с параметрами
    /// </summary>
    /// <param name="number">Номер вагона</param>
    /// <param name="weight">Вес вагона</param>
    /// <param name="seats">Количество мест</param>
    public PassengerWagon(int number, double weight, int seats) : base(number, weight)
    {
        if (seats <= 0)
            throw new ArgumentException("Количество мест должно быть положительным числом.");
        _seats = seats;
    }

    /// <summary>
    /// Конструктор копирования
    /// </summary>
    /// <param name="other">Другой объект PassengerWagon для копирования</param>
    public PassengerWagon(PassengerWagon other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);
        _seats = other.Seats;
    }

    #endregion

    #region Методы

    /// <summary>
    /// Аналог оператора присваивания
    /// </summary>
    /// <param name="other">Другой пассажирский вагон</param>
    public override void AssignFrom(Wagon other)
    {
        base.AssignFrom(other);
        if (other is PassengerWagon passengerWagon)
        {
            Seats = passengerWagon.Seats;
        }
    }

    /// <summary>
    /// Клонирование объекта
    /// </summary>
    /// <returns>Клон объекта PassengerWagon</returns>
    public override object Clone()
    {
        return new PassengerWagon(this);
    }

    /// <summary>
    /// Бронирует указанное место в вагоне
    /// </summary>
    /// <param name="seatNumber">Номер места для бронирования</param>
    /// <exception cref="ArgumentException">Выбрасывается, если номер места некорректен</exception>
    public void BookSeat(int seatNumber)
    {
        if (seatNumber <= 0 || seatNumber > Seats)
            throw new ArgumentException("Некорректный номер места.");
        Console.WriteLine($"Место {seatNumber} забронировано в вагоне №{Number}.");
    }

    /// <summary>
    /// Вывод информации о вагоне
    /// </summary>
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Количество мест: {Seats}");
    }

    #endregion
}