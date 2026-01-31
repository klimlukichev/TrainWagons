using System.Collections.Generic;
using TrainWagons;
using TrainWagons.Factory.Abstract;

namespace UI.Mock;

/// <summary>
/// Генератор железнодорожных вагонов
/// </summary>
class TrainWagonsGenerator
{
  /// <summary>
  /// Генерация списка тестовых вагонов
  /// </summary>
  /// <returns>Список железнодорожных вагонов</returns>
  public static List<Wagon> GenerateTestList()
  {
    return
    [
      // Эконом вагоны
      new EconomyPassengerWagon
      {
        Number = 1,
        Weight = 2500,
        Seats = 54,
        TicketPrice = 1500
      },
      new EconomyPassengerWagon
      {
        Number = 2,
        Weight = 2600,
        Seats = 48,
        TicketPrice = 1800
      },

      // Люкс вагоны
      new LuxPassengerWagon
      {
        Number = 3,
        Weight = 2800,
        Seats = 36,
        HasPrivateCompartments = true
      },
      new LuxPassengerWagon
      {
        Number = 4,
        Weight = 2900,
        Seats = 32,
        HasPrivateCompartments = true
      },

      // Вагоны с холодильником
      new RefrigeratedFreightWagon
      {
        Number = 5,
        Weight = 3200,
        Capacity = 4000,
        Temperature = -18
      },
      new RefrigeratedFreightWagon
      {
        Number = 6,
        Weight = 3400,
        Capacity = 4500,
        Temperature = -25
      },

      // Вагоны-цистерны
      new TankFreightWagon
      {
        Number = 7,
        Weight = 2800,
        Capacity = 5000,
        LiquidType = "Нефть"
      },
      new TankFreightWagon
      {
        Number = 8,
        Weight = 3000,
        Capacity = 5500,
        LiquidType = "Бензин"
      }
    ];
  }
}