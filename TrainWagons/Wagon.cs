namespace TrainWagons
{
  /// <summary>
  /// Общий класс вагона
  /// </summary>
  public class Wagon
  {
    private int _number;
    private double _weight;
    private string _type;
    
    /// <summary>
    /// Получение номера вагона
    /// </summary>
    /// <returns>Номер вагона</returns>
    public int GetNumber()
    {
      return _number;
    }
    /// <summary>
    /// Изменение номера вагона
    /// </summary>
    /// <param name="value">Номер вагона</param>
    /// <exception cref="ArgumentException">Отрицательный номер вагона</exception>
    public void SetNumber(int value)
    {
      if (value <= 0)
        throw new ArgumentException("Номер вагона должен быть положительным числом.");
      _number = value;
    }
    /// <summary>
    /// Получение веса вагона
    /// </summary>
    /// <returns>Вес вагона</returns>
    public double GetWeight()
    {
      return _weight;
    }
    /// <summary>
    /// Изменение веса вагона
    /// </summary>
    /// <param name="value">Вес вагона</param>
    /// <exception cref="ArgumentException">Отрицательный вес вагона</exception>
    public void SetWeight(double value)
    {
      if (value <= 0)
        throw new ArgumentException("Вес вагона должен быть положительным числом.");
      _weight = value;
    }
    
    /// <summary>
    /// Получение типа вагона
    /// </summary>
    /// <returns>Тип вагона</returns>
    public string GetType()
    {
      return _type;
    }
    /// <summary>
    /// Изменение типа вагона
    /// </summary>
    /// <param name="value">Тип вагона</param>
    /// <exception cref="ArgumentException">Пустой тип вагона</exception>
    public void SetType(string value)
    {
      if (string.IsNullOrWhiteSpace(value))
        throw new ArgumentException("Тип вагона не может быть пустым.");
      _type = value;
    }
    
    /// <summary>
    /// Вывод информации о вагоне (номер, вес, тип)
    /// </summary>
    public virtual void DisplayInfo()
    {
      Console.WriteLine($"Вагон №{this.GetNumber()}, Вес: {this.GetWeight()} тонн, Тип: {this.GetType()}");
    }
    /// <summary>
    /// Конструктор с 3-мя параметрами
    /// </summary>
    /// <param name="number">Номер</param>
    /// <param name="weight">Вес</param>
    /// <param name="type">Тип</param>
    public Wagon(int number, double weight, string type)
    {
      this.SetNumber(number);
      this.SetWeight(weight);
      this.SetType(type);
    }
    /// <summary>
    /// Конструктор без параметров
    /// </summary>
    public Wagon()
    {
      
    }


  }
}