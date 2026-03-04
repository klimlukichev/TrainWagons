using System.Text.Json;
using System.Text.Json.Serialization;
using TrainWagons;

namespace Server;

/// <summary>
/// Репозиторий вагонов с хранением в JSON.
/// </summary>
public class WagonRepository
{
  #region Объявление полей класса

  /// <summary>
  /// Путь к файлу хранилища данных.
  /// </summary>
  private readonly string _filePath;

  /// <summary>
  /// Внутренний список вагонов.
  /// </summary>
  private readonly List<Wagon> _wagons = [];

  /// <summary>
  /// Настройки сериализации JSON.
  /// </summary>
  private readonly JsonSerializerOptions _jsonOptions;

  /// <summary>
  /// Объект для потокобезопасной блокировки.
  /// </summary>
  private readonly Lock _lock = new();

  /// <summary>
  /// Флаг, указывающий на повреждение файла данных.
  /// </summary>
  private bool _isFileCorrupted;

  #endregion

  #region Объявление конструкторов

  /// <summary>
  /// Создаёт репозиторий и загружает данные из файла.
  /// </summary>
  /// <param name="parFilePath">Путь к файлу.</param>
  public WagonRepository(string parFilePath)
  {
    _filePath = parFilePath;
    _jsonOptions = new JsonSerializerOptions
    {
      PropertyNameCaseInsensitive = true,
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      WriteIndented = true
    };
    _jsonOptions.Converters.Add(new JsonStringEnumConverter());
    _jsonOptions.Converters.Add(new WagonJsonConverter());
  }

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Возвращает все вагоны.
  /// </summary>
  public RepositoryResult<IReadOnlyList<Wagon>> GetAll()
  {
    LoadFromFile();
    if (_isFileCorrupted)
    {
        return RepositoryResult<IReadOnlyList<Wagon>>.Failure("Файл данных поврежден. Чтение невозможно.", isSystemError: true);
    }
    return RepositoryResult<IReadOnlyList<Wagon>>.Success(_wagons.OrderBy(wagon => wagon.Id).ToList());
  }

  /// <summary>
  /// Возвращает вагон по идентификатору.
  /// </summary>
  /// <param name="parId">Идентификатор вагона.</param>
  public RepositoryResult<Wagon?> GetById(int parId)
  {
    LoadFromFile();
    if (_isFileCorrupted)
    {
        return RepositoryResult<Wagon?>.Failure("Файл данных поврежден. Чтение невозможно.", isSystemError: true);
    }
    return RepositoryResult<Wagon?>.Success(_wagons.FirstOrDefault(parWagon => parWagon.Id == parId));
  }

  /// <summary>
  /// Добавляет вагон с валидацией.
  /// </summary>
  /// <param name="parWagon">Вагон.</param>
  public RepositoryResult<int> Add(Wagon parWagon)
  {
    parWagon.Id = 0;
    var validationResult = Validate(parWagon, true);
    if (!validationResult.IsValid)
    {
      return RepositoryResult<int>.Failure(validationResult.ErrorMessages);
    }

    lock (_lock)
    {
      LoadFromFile();
      if (_isFileCorrupted)
      {
        return RepositoryResult<int>.Failure("Файл данных поврежден. Запись невозможна.", isSystemError: true);
      }

      parWagon.Id = _wagons.Count == 0 ? 1 : _wagons.Max(parE => parE.Id) + 1;
      _wagons.Add(parWagon);
      SaveToFile();
      if (_isFileCorrupted)
      {
          return RepositoryResult<int>.Failure("Ошибка при сохранении данных.", isSystemError: true);
      }
      return RepositoryResult<int>.Success(parWagon.Id);
    }
  }

  /// <summary>
  /// Обновляет вагон по идентификатору.
  /// </summary>
  /// <param name="parWagon">Вагон.</param>
  public RepositoryResult<bool> Update(Wagon parWagon)
  {
    var validationResult = Validate(parWagon, false);
    if (!validationResult.IsValid)
    {
      return RepositoryResult<bool>.Failure(validationResult.ErrorMessages);
    }

    lock (_lock)
    {
      LoadFromFile();
      if (_isFileCorrupted)
      {
          return RepositoryResult<bool>.Failure("Файл данных поврежден. Запись невозможна.", isSystemError: true);
      }

      var existing = _wagons.FirstOrDefault(parE => parE.Id == parWagon.Id);
      if (existing is null)
      {
        return RepositoryResult<bool>.Failure("Объект с указанным ID не найден");
      }

      _wagons.Remove(existing);
      _wagons.Add(parWagon);
      SaveToFile();
      if (_isFileCorrupted)
      {
           return RepositoryResult<bool>.Failure("Ошибка при сохранении данных.", isSystemError: true);
      }
      return RepositoryResult<bool>.Success(true);
    }
  }

  /// <summary>
  /// Удаляет вагон по идентификатору.
  /// </summary>
  /// <param name="parId">Идентификатор вагона.</param>
  public RepositoryResult<bool> Delete(int parId)
  {
    lock (_lock)
    {
      LoadFromFile();
      if (_isFileCorrupted)
      {
          return RepositoryResult<bool>.Failure("Файл данных поврежден. Удаление невозможно.", isSystemError: true);
      }

      var wagon = _wagons.FirstOrDefault(e => e.Id == parId);
      if (wagon is null)
      {
        return RepositoryResult<bool>.Failure("Объект не найден");
      }

      _wagons.Remove(wagon);
      SaveToFile();
      if (_isFileCorrupted)
      {
          return RepositoryResult<bool>.Failure("Ошибка при сохранении данных.", isSystemError: true);
      }
      return RepositoryResult<bool>.Success(true);
    }
  }

  /// <summary>
  /// Валидация вагона.
  /// </summary>
  /// <param name="parWagon">Вагон.</param>
  /// <param name="parIsNew">Является ли новым.</param>
  private WagonValidationResult Validate(Wagon parWagon, bool parIsNew)
  {
    var errors = WagonValidator.Validate(parWagon, parRequireId: !parIsNew);
    return new WagonValidationResult
    {
      IsValid = errors.Count == 0,
      ErrorMessages = errors
    };
  }

  /// <summary>
  /// Загрузка данных из файла.
  /// </summary>
  private void LoadFromFile()
  {
    if (!File.Exists(_filePath))
    {
      SaveToFile();
      return;
    }

    try
    {
      var json = File.ReadAllText(_filePath);
      if (string.IsNullOrWhiteSpace(json))
      {
        return;
      }

      var items = JsonSerializer.Deserialize<List<Wagon>>(json, _jsonOptions);
      if (items == null)
      {
        return;
      }
      
      _wagons.Clear();
      _wagons.AddRange(items);
      _isFileCorrupted = false;
    }
    catch (Exception ex)
    {
      ServerLogger.LogWarning($"Ошибка загрузки данных из файла '{_filePath}': ${ex.Message}");
      _isFileCorrupted = true;
    }
  }

  /// <summary>
  /// Сохранение данных в файл.
  /// </summary>
  private void SaveToFile()
  {
    if (_isFileCorrupted)
    {
        ServerLogger.LogError($"Попытка записи в поврежденный файл '{_filePath}' заблокирована.");
        return;
    }

    try
    {
      var directory = Path.GetDirectoryName(_filePath);
      if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
      {
        Directory.CreateDirectory(directory);
      }

      var json = JsonSerializer.Serialize(_wagons, _jsonOptions);
      File.WriteAllText(_filePath, json);
    }
    catch (Exception ex)
    {
      ServerLogger.LogWarning($"Ошибка сохранения данных в файл '{_filePath}': ${ex.Message}");
      _isFileCorrupted = true;
    }
  }

  #endregion
}