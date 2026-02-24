using System.Text.Json;
using System.Text.Json.Serialization;

namespace TrainWagons;

/// <summary>
/// JSON-конвертер для полиморфной сериализации/десериализации вагонов по полю typeName.
/// </summary>
public class WagonJsonConverter : JsonConverter<Wagon>
{
  #region Объявление полей класса

  /// <summary>
  /// Словарь соответствия строкового типа (typeName) и типа CLR.
  /// </summary>
  private static readonly Dictionary<string, Type> _typeMap = new(StringComparer.OrdinalIgnoreCase)
  {
    ["EconomyPassengerWagon"] = typeof(EconomyPassengerWagon),
    ["LuxPassengerWagon"] = typeof(LuxPassengerWagon),
    ["RefrigeratedFreightWagon"] = typeof(RefrigeratedFreightWagon),
    ["TankFreightWagon"] = typeof(TankFreightWagon)
  };

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Десериализует вагон на основе значения typeName.
  /// </summary>
  public override Wagon? Read(ref Utf8JsonReader refReader, Type parTypeToConvert, JsonSerializerOptions parOptions)
  {
    using var document = JsonDocument.ParseValue(ref refReader);

    if (!document.RootElement.TryGetProperty("typeName", out var typeElement) || typeElement.ValueKind != JsonValueKind.String)
    {
      throw new JsonException("Поле typeName обязательно для вагона.");
    }

    var typeName = typeElement.GetString();
    if (string.IsNullOrWhiteSpace(typeName) || !_typeMap.TryGetValue(typeName, out var targetType))
    {
      throw new JsonException($"Неизвестный тип вагона: {typeName}");
    }

    var json = document.RootElement.GetRawText();
    return (Wagon?)JsonSerializer.Deserialize(json, targetType, CreateSafeOptions(parOptions));
  }

  /// <summary>
  /// Сериализует вагон с учётом фактического типа.
  /// </summary>
  public override void Write(Utf8JsonWriter parWriter, Wagon parValue, JsonSerializerOptions parOptions)
  {
    if (parValue is null)
    {
      parWriter.WriteNullValue();
      return;
    }

    var runtimeType = parValue.GetType();
    JsonSerializer.Serialize(parWriter, (object)parValue, runtimeType, CreateSafeOptions(parOptions));
  }

  private static JsonSerializerOptions CreateSafeOptions(JsonSerializerOptions parBaseOptions)
  {
    var safeOptions = new JsonSerializerOptions(parBaseOptions);
    for (var i = safeOptions.Converters.Count - 1; i >= 0; i--)
    {
      if (safeOptions.Converters[i] is WagonJsonConverter)
      {
        safeOptions.Converters.RemoveAt(i);
      }
    }

    return safeOptions;
  }

  #endregion
}