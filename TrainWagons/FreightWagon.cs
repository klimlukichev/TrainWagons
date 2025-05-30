using CommunityToolkit.Mvvm.ComponentModel;

namespace TrainWagons;

/// <summary>
/// Грузовой вагон
/// </summary>
public partial class FreightWagon : Wagon
{
    #region Поля класса

    [ObservableProperty]
    private double _capacity;

    #endregion

    #region Конструкторы

    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public FreightWagon() : base()
    {
        _capacity = 0.0;
    }

    /// <summary>
    /// Конструктор с параметрами
    /// </summary>
    /// <param name="number">Номер вагона</param>
    /// <param name="weight">Вес вагона</param>
    /// <param name="capacity">Грузоподъемность</param>
    public FreightWagon(int number, double weight, double capacity) : base(number, weight)
    {
        if (capacity <= 0)
            throw new ArgumentException("Грузоподъемность должна быть положительным числом.");
        _capacity = capacity;
    }

    /// <summary>
    /// Конструктор копирования
    /// </summary>
    /// <param name="other">Другой объект FreightWagon для копирования</param>
    public FreightWagon(FreightWagon other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);
        _capacity = other.Capacity;
    }

    #endregion

    #region Методы

    /// <summary>
    /// Аналог оператора присваивания
    /// </summary>
    /// <param name="other">Другой грузовой вагон</param>
    public override void AssignFrom(Wagon other)
    {
        base.AssignFrom(other);
        if (other is FreightWagon freightWagon)
        {
            Capacity = freightWagon.Capacity;
        }
    }

    /// <summary>
    /// Клонирование объекта
    /// </summary>
    /// <returns>Клон объекта FreightWagon</returns>
    public override object Clone()
    {
        return new FreightWagon(this);
    }

    /// <summary>
    /// Загрузка вагона
    /// </summary>
    /// <param name="cargoWeight">Вес груза</param>
    /// <exception cref="ArgumentException">Выбрасывается при некорректном весе груза</exception>
    public void LoadCargo(double cargoWeight)
    {
        if (cargoWeight <= 0)
            throw new ArgumentException("Вес груза должен быть положительным числом.");
        if (cargoWeight > Capacity)
            throw new ArgumentException("Груз слишком тяжелый для этого вагона.");
        Console.WriteLine($"Груз весом {cargoWeight} тонн загружен в вагон №{Number}.");
    }

    /// <summary>
    /// Вывод информации о вагоне
    /// </summary>
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Грузоподъемность: {Capacity} тонн");
    }

    #endregion
}