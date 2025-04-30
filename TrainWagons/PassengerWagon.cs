namespace TrainWagons;

/// <summary>
/// Представляет пассажирский вагон, наследующий от базового класса <see cref="Wagon"/>.
/// Содержит информацию о количестве мест и позволяет бронировать места.
/// </summary>
public class PassengerWagon : Wagon
{
    private int _seats;

    /// <summary>
    /// Возвращает общее количество мест в вагоне.
    /// </summary>
    /// <returns>Количество мест в вагоне.</returns>
    public int GetSeats()
    {
        return _seats;
    }

    /// <summary>
    /// Устанавливает количество мест в вагоне.
    /// </summary>
    /// <param name="value">Количество мест. Должно быть положительным числом.</param>
    /// <exception cref="ArgumentException">Выбрасывается, если значение меньше или равно нулю.</exception>
    public void SetSeats(int value)
    {
        if (value <= 0)
            throw new ArgumentException("Количество мест должно быть положительным числом.");
        _seats = value;
    }

    /// <summary>
    /// Бронирует указанное место в вагоне.
    /// </summary>
    /// <param name="seatNumber">Номер места для бронирования.</param>
    /// <exception cref="ArgumentException">Выбрасывается, если номер места некорректен.</exception>
    /// <remarks>При успешном бронировании выводит сообщение в консоль.</remarks>
    public void BookSeat(int seatNumber)
    {
        if (seatNumber <= 0 || seatNumber > this.GetSeats())
            throw new ArgumentException("Некорректный номер места.");
        Console.WriteLine($"Место {seatNumber} забронировано в вагоне №{this.GetNumber()}.");
    }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="PassengerWagon"/> с указанными параметрами.
    /// </summary>
    /// <param name="number">Номер вагона.</param>
    /// <param name="weight">Вес вагона.</param>
    /// <param name="type">Тип вагона.</param>
    /// <param name="seats">Количество мест в вагоне.</param>
    public PassengerWagon(int number, double weight, string type, int seats)
        : base(number, weight, type)
    {
        this.SetSeats(seats);
    }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="PassengerWagon"/> с параметрами по умолчанию.
    /// </summary>
    public PassengerWagon()
    {
    }
}