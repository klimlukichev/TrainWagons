using System.ComponentModel.DataAnnotations;

namespace TrainWagons;

/// <summary>
/// Общая валидация вагонов по атрибутам и бизнес-правилам.
/// </summary>
public static class WagonValidator
{
  /// <summary>
  /// Проверяет корректность вагона и возвращает список ошибок.
  /// </summary>
  /// <param name="parWagon">Вагон для проверки.</param>
  /// <param name="parRequireId">Нужно ли требовать положительный Id.</param>
  public static List<string> Validate(Wagon parWagon, bool parRequireId)
  {
    var context = new ValidationContext(parWagon);
    var validationResults = new List<ValidationResult>();
    _ = Validator.TryValidateObject(parWagon, context, validationResults, true);

    if (parRequireId && parWagon.Id <= 0)
    {
      validationResults.Add(new ValidationResult("ID должен быть больше 0 при обновлении."));
    }

    if (!string.Equals(parWagon.TypeName, parWagon.GetType().Name, StringComparison.Ordinal))
    {
      validationResults.Add(new ValidationResult("Поле TypeName должно совпадать с фактическим типом объекта."));
    }

    return validationResults
      .Select(vr => vr.ErrorMessage ?? "Неизвестная ошибка валидации")
      .ToList();
  }
}