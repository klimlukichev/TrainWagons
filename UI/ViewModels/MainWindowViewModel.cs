using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using ProgressWindow;
using ReactiveUI;
using TrainWagons;
using TrainWagons.Factory;
using TrainWagons.Factory.Abstract;
using TrainWagons.Factory.Method;
using UI.Models;
using UI.ViewModels.EditWagon;

namespace UI.ViewModels;

/// <summary>
/// ViewModel для главного окна приложения, управляющая списком вагонов и их редактированием.
/// </summary>
public class MainWindowViewModel : ViewModelBase
{
  #region Поля

  /// <summary>
  /// Массив создателей фабрик для различных типов вагонов.
  /// </summary>
  private readonly IFactoryMethod[] _factoryCreators;

  /// <summary>
  /// Полный список вагонов без фильтрации.
  /// </summary>
  private readonly List<Wagon> _allWagons = [];

  /// <summary>
  /// Отфильтрованное представление списка для отображения.
  /// </summary>
  private IReadOnlyList<Wagon> _filteredWagons = Array.Empty<Wagon>();

  /// <summary>
  /// Источник отмены фильтра.
  /// </summary>
  private CancellationTokenSource? _filterCts;

  /// <summary>
  /// Текущая фабрика для создания вагонов.
  /// </summary>
  private IFactory? _currentFactory;

  /// <summary>
  /// Индекс выбранной фабрики в массиве _factoryCreators.
  /// </summary>
  private int _selectedFactoryIndex;

  /// <summary>
  /// Выбранный вагон в списке.
  /// </summary>
  private Wagon? _selectedWagon;

  /// <summary>
  /// Флаг, показывающий, что сейчас идёт генерация.
  /// </summary>
  private bool _isGenerationInProgress;

  /// <summary>
  /// Флаг, показывающий, что сейчас пересчитывается фильтр.
  /// </summary>
  private bool _isFilterInProgress;

  /// <summary>
  /// Текстовый фильтр по типу вагона.
  /// </summary>
  private string _typeFilter = string.Empty;

  /// <summary>
  /// Минимальное значение веса в фильтре.
  /// </summary>
  private double? _minWeightFilter;

  /// <summary>
  /// Максимальное значение веса в фильтре.
  /// </summary>
  private double? _maxWeightFilter;

  /// <summary>
  /// Краткое описание текущего фильтра.
  /// </summary>
  private string _filterSummary = "Фильтр: нет";

  /// <summary>
  /// Размер пачки обновления прогресса при генерации.
  /// </summary>
  private readonly int _generationChunkSize = 2000;

  /// <summary>
  /// Максимальное число строк, которые добавляем в таблицу за один прогон фильтра.
  /// </summary>
  private const int MaxDisplayedWagons = 20_000;

  #endregion

  #region Свойства

  /// <summary>
  /// Отфильтрованные вагоны для отображения.
  /// </summary>
  public IReadOnlyList<Wagon> FilteredWagons
  {
    get => _filteredWagons;
    private set => this.RaiseAndSetIfChanged(ref _filteredWagons, value);
  }

  /// <summary>
  /// Выбранный вагон в списке.
  /// </summary>
  public Wagon? SelectedWagon
  {
    get => _selectedWagon;
    set
    {
      this.RaiseAndSetIfChanged(ref _selectedWagon, value);
      this.RaisePropertyChanged(nameof(CanEditOrDelete));
    }
  }

  /// <summary>
  /// Индекс выбранной фабрики в списке фабрик.
  /// </summary>
  public int SelectedFactoryIndex
  {
    get => _selectedFactoryIndex;
    set => this.RaiseAndSetIfChanged(ref _selectedFactoryIndex, value);
  }

  /// <summary>
  /// Флаг выполнения генерации.
  /// </summary>
  public bool IsGenerationInProgress
  {
    get => _isGenerationInProgress;
    private set
    {
      this.RaiseAndSetIfChanged(ref _isGenerationInProgress, value);
      this.RaisePropertyChanged(nameof(CanEditOrDelete));
      this.RaisePropertyChanged(nameof(IsFactorySelected));
    }
  }

  /// <summary>
  /// Флаг выполнения фильтрации.
  /// </summary>
  public bool IsFilterInProgress
  {
    get => _isFilterInProgress;
    private set => this.RaiseAndSetIfChanged(ref _isFilterInProgress, value);
  }

  /// <summary>
  /// Флаг, указывающий, можно ли редактировать или удалять выбранный вагон.
  /// </summary>
  public bool CanEditOrDelete => SelectedWagon != null && !IsGenerationInProgress;

  /// <summary>
  /// Флаг, указывающий, выбрана ли фабрика.
  /// </summary>
  public bool IsFactorySelected => _currentFactory != null && !IsGenerationInProgress;

  /// <summary>
  /// Текстовый фильтр по типу.
  /// </summary>
  public string TypeFilter
  {
    get => _typeFilter;
    set => this.RaiseAndSetIfChanged(ref _typeFilter, value);
  }

  /// <summary>
  /// Минимальный вес.
  /// </summary>
  public double? MinWeightFilter
  {
    get => _minWeightFilter;
    set => this.RaiseAndSetIfChanged(ref _minWeightFilter, value);
  }

  /// <summary>
  /// Максимальный вес.
  /// </summary>
  public double? MaxWeightFilter
  {
    get => _maxWeightFilter;
    set => this.RaiseAndSetIfChanged(ref _maxWeightFilter, value);
  }

  /// <summary>
  /// Минимальный вес для фильтра (границы контрола).
  /// </summary>
  public double MinWeightBound => FilterBounds.WeightMin;

  /// <summary>
  /// Максимальный вес для фильтра (границы контрола).
  /// </summary>
  public double MaxWeightBound => FilterBounds.WeightMax;

  /// <summary>
  /// Строка с описанием активного фильтра.
  /// </summary>
  public string FilterSummary
  {
    get => _filterSummary;
    private set => this.RaiseAndSetIfChanged(ref _filterSummary, value);
  }

  /// <summary>
  /// Взаимодействие для отображения диалога редактирования вагона.
  /// </summary>
  public Interaction<ViewModelBase, Wagon?> ShowEditWagonDialog { get; }

  /// <summary>
  /// Взаимодействие для запуска окна прогресса.
  /// </summary>
  public Interaction<Func<IProgressWindow, CancellationToken, Task>, Unit> RunWithProgressInteraction { get; }

  /// <summary>
  /// Команда для добавления пассажирского вагона.
  /// </summary>
  public ReactiveCommand<Unit, Unit> AddPassengerWagonCommand { get; }

  /// <summary>
  /// Команда для добавления грузового вагона.
  /// </summary>
  public ReactiveCommand<Unit, Unit> AddFreightWagonCommand { get; }

  /// <summary>
  /// Команда для редактирования выбранного вагона.
  /// </summary>
  public ReactiveCommand<Unit, Unit> EditCommand { get; }

  /// <summary>
  /// Команда для удаления выбранного вагона.
  /// </summary>
  public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

  /// <summary>
  /// Команда для генерации тестового списка вагонов.
  /// </summary>
  public ReactiveCommand<Unit, Unit> GenerateTestWagonsCommand { get; }

  /// <summary>
  /// Команда для применения фильтра.
  /// </summary>
  public ReactiveCommand<Unit, Unit> ApplyFilterCommand { get; }

  /// <summary>
  /// Команда для сброса фильтра.
  /// </summary>
  public ReactiveCommand<Unit, Unit> ResetFilterCommand { get; }

  #endregion

  #region Конструкторы

  /// <summary>
  /// Конструктор по умолчанию.
  /// </summary>
  public MainWindowViewModel()
  {
    ShowEditWagonDialog = new Interaction<ViewModelBase, Wagon?>();
    RunWithProgressInteraction = new Interaction<Func<IProgressWindow, CancellationToken, Task>, Unit>();

    _factoryCreators = [
        new EconomyRefrigeratedFactoryMethod(),
        new LuxTankFactoryMethod(),
        new PrototypeFactoryMethod(GetEconomyRegrigeratedPrototypesAsync),
        new PrototypeFactoryMethod(GetLuxTankPrototypesAsync),
    ];

    var canUseFactory = this.WhenAnyValue(x => x.IsFactorySelected, x => x.IsGenerationInProgress,
      (selected, busy) => selected && !busy);
    var canModify = this.WhenAnyValue(x => x.CanEditOrDelete);

    AddPassengerWagonCommand = ReactiveCommand.CreateFromTask(AddPassengerWagonAsync, canUseFactory);
    AddFreightWagonCommand = ReactiveCommand.CreateFromTask(AddFreightWagonAsync, canUseFactory);
    EditCommand = ReactiveCommand.CreateFromTask(EditWagonAsync, canModify);
    DeleteCommand = ReactiveCommand.CreateFromTask(DeleteWagonAsync, canModify);
    GenerateTestWagonsCommand = ReactiveCommand.CreateFromTask(GenerateTestWagonsAsync, canUseFactory);
    ApplyFilterCommand = ReactiveCommand.CreateFromTask(ApplyFilterAsync, this.WhenAnyValue(x => x.IsGenerationInProgress, busy => !busy));
    ResetFilterCommand = ReactiveCommand.CreateFromTask(ResetFilterAsync, this.WhenAnyValue(x => x.IsGenerationInProgress, busy => !busy));

    this.WhenAnyValue(x => x.SelectedFactoryIndex)
        .Select(index => Observable.FromAsync(() => UpdateFactoryAsync(index)))
        .Concat()
        .Subscribe();
  }

  #endregion

  #region Методы

  /// <summary>
  /// Обновляет текущую фабрику в зависимости от выбранного индекса.
  /// </summary>
  /// <param name="index">Индекс выбранной фабрики.</param>
  private async Task UpdateFactoryAsync(int index)
  {
    if (index < 0 || index >= _factoryCreators.Length)
    {
      _currentFactory = null;
    }
    else
    {
      _currentFactory = await _factoryCreators[index].CreateFactoryAsync();
    }
    this.RaisePropertyChanged(nameof(IsFactorySelected));
  }

  /// <summary>
  /// Применяет фильтр к текущему списку вагонов.
  /// </summary>
  private async Task ApplyFilterAsync()
  {
    _filterCts?.Cancel();
    var cts = new CancellationTokenSource();
    _filterCts = cts;

    IsFilterInProgress = true;
    var previousSelection = SelectedWagon;

    var typeFilter = TypeFilter;
    var hasMin = MinWeightFilter.HasValue;
    var hasMax = MaxWeightFilter.HasValue;
    var min = hasMin ? Math.Clamp(MinWeightFilter!.Value, FilterBounds.WeightMin, FilterBounds.WeightMax) : FilterBounds.WeightMin;
    var max = hasMax ? Math.Clamp(MaxWeightFilter!.Value, FilterBounds.WeightMin, FilterBounds.WeightMax) : FilterBounds.WeightMax;
    const double tolerance = 0.0001;

    try
    {
      var (totalCount, toDisplay) = await Task.Run(() =>
      {
        var token = cts.Token;
        token.ThrowIfCancellationRequested();

        IEnumerable<Wagon> query = _allWagons;

        if (!string.IsNullOrWhiteSpace(typeFilter))
        {
          query = query.Where(wagon => wagon.TypeName.Contains(typeFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (hasMin)
        {
          query = query.Where(wagon => wagon.Weight >= min - tolerance);
        }

        if (hasMax)
        {
          query = query.Where(wagon => wagon.Weight <= max + tolerance);
        }

        var toDisplay = new List<Wagon>(Math.Min(MaxDisplayedWagons, _allWagons.Count));
        var count = 0;

        foreach (var wagon in query)
        {
          token.ThrowIfCancellationRequested();
          count++;
          if (toDisplay.Count < MaxDisplayedWagons)
          {
            toDisplay.Add(wagon);
          }
        }

        return (count, (IReadOnlyList<Wagon>)toDisplay);
      }, cts.Token);

      await Dispatcher.UIThread.InvokeAsync(() =>
      {
        FilteredWagons = toDisplay;

        if (previousSelection != null && toDisplay.Contains(previousSelection))
        {
          SelectedWagon = previousSelection;
        }
        else
        {
          SelectedWagon = FilteredWagons.FirstOrDefault();
        }

        FilterSummary = BuildFilterSummary(totalCount, FilteredWagons.Count);
      });
    }
    catch (OperationCanceledException)
    {
    }
    finally
    {
      if (_filterCts == cts)
      {
        _filterCts.Dispose();
        _filterCts = null;
      }
      IsFilterInProgress = false;
    }
  }

  /// <summary>
  /// Строит строку с описанием фильтра.
  /// </summary>
  /// <returns>Строка статуса фильтра.</returns>
  private string BuildFilterSummary(int totalCount, int displayedCount)
  {
    var parts = new List<string>();
    if (!string.IsNullOrWhiteSpace(TypeFilter))
    {
      parts.Add($"тип содержит \"{TypeFilter}\"");
    }

    if (MinWeightFilter.HasValue)
    {
      parts.Add($"вес от {MinWeightFilter.Value:N0}");
    }

    if (MaxWeightFilter.HasValue)
    {
      parts.Add($"вес до {MaxWeightFilter.Value:N0}");
    }

    var filterPart = parts.Count == 0 ? "нет" : string.Join(", ", parts);
    var countPart = $"найдено {totalCount:N0}";

    if (displayedCount < totalCount)
    {
      countPart += $" (показано {displayedCount:N0})";
    }

    return $"Фильтр: {filterPart}; {countPart}";
  }

  /// <summary>
  /// Сбрасывает фильтры и применяет их заново.
  /// </summary>
  private async Task ResetFilterAsync()
  {
    TypeFilter = string.Empty;
    MinWeightFilter = null;
    MaxWeightFilter = null;
    await ApplyFilterAsync();
  }

  /// <summary>
  /// Получает прототипы пассажирского и грузового вагонов.
  /// </summary>
  /// <param name="createPassengerViewModel">Функция для создания ViewModel пассажирского вагона.</param>
  /// <param name="createDefaultPassenger">Функция для создания пассажирского вагона по умолчанию.</param>
  /// <param name="createFreightViewModel">Функция для создания ViewModel грузового вагона.</param>
  /// <param name="createDefaultFreight">Функция для создания грузового вагона по умолчанию.</param>
  /// <returns>Кортеж с прототипами пассажирского и грузового вагонов.</returns>
  private async Task<(PassengerWagon, FreightWagon)> GetPrototypesAsync(
    Func<ViewModelBase> createPassengerViewModel,
    Func<PassengerWagon> createDefaultPassenger,
    Func<ViewModelBase> createFreightViewModel,
    Func<FreightWagon> createDefaultFreight)
  {
    var passengerVM = createPassengerViewModel();
    var passengerPrototype = await ShowEditWagonDialog.Handle(passengerVM) as PassengerWagon ?? createDefaultPassenger();

    var freightVM = createFreightViewModel();
    var freightPrototype = await ShowEditWagonDialog.Handle(freightVM) as FreightWagon ?? createDefaultFreight();

    return (passengerPrototype, freightPrototype);
  }

  /// <summary>
  /// Получает прототипы эконом и вагона с холодильником.
  /// </summary>
  /// <returns>Кортеж с прототипами эконом и вагона с холодильником.</returns>
  private Task<(PassengerWagon, FreightWagon)> GetEconomyRegrigeratedPrototypesAsync() =>
    GetPrototypesAsync(
        () => new EditEconomyPassengerWagonViewModel(),
        () => new EconomyPassengerWagon(),
        () => new EditRefrigeratedFreightWagonViewModel(),
        () => new RefrigeratedFreightWagon());

  /// <summary>
  /// Получает прототипы люкс и цистерны вагонов.
  /// </summary>
  /// <returns>Кортеж с прототипами люкс и цистерны вагонов.</returns>
  private Task<(PassengerWagon, FreightWagon)> GetLuxTankPrototypesAsync() =>
      GetPrototypesAsync(
          () => new EditLuxPassengerWagonViewModel(),
          () => new LuxPassengerWagon(),
          () => new EditTankFreightWagonViewModel(),
          () => new TankFreightWagon());

  /// <summary>
  /// Добавляет новый пассажирский вагон.
  /// </summary>
  private async Task AddPassengerWagonAsync()
  {
    if (_currentFactory == null) return;
    var wagon = _currentFactory.CreatePassengerWagon();
    ViewModelBase vm = wagon switch
    {
      EconomyPassengerWagon => new EditEconomyPassengerWagonViewModel((EconomyPassengerWagon)wagon, EditMode.Create),
      LuxPassengerWagon => new EditLuxPassengerWagonViewModel((LuxPassengerWagon)wagon, EditMode.Create),
      _ => throw new NotSupportedException()
    };
    var result = await ShowEditWagonDialog.Handle(vm);
    if (result != null)
    {
      _allWagons.Add(result);
      SelectedWagon = result;
      await ApplyFilterAsync();
    }
  }

  /// <summary>
  /// Добавляет новый грузовой вагон.
  /// </summary>
  private async Task AddFreightWagonAsync()
  {
    if (_currentFactory == null) return;
    var wagon = _currentFactory.CreateFreightWagon();
    ViewModelBase vm = wagon switch
    {
      RefrigeratedFreightWagon => new EditRefrigeratedFreightWagonViewModel((RefrigeratedFreightWagon)wagon, EditMode.Create),
      TankFreightWagon => new EditTankFreightWagonViewModel((TankFreightWagon)wagon, EditMode.Create),
      _ => throw new NotSupportedException()
    };
    var result = await ShowEditWagonDialog.Handle(vm);
    if (result != null)
    {
      _allWagons.Add(result);
      SelectedWagon = result;
      await ApplyFilterAsync();
    }
  }

  /// <summary>
  /// Редактирует выбранный вагон.
  /// </summary>
  private async Task EditWagonAsync()
  {
    ViewModelBase? vm = SelectedWagon switch
    {
      EconomyPassengerWagon economy => new EditEconomyPassengerWagonViewModel(economy, EditMode.Edit),
      LuxPassengerWagon lux => new EditLuxPassengerWagonViewModel(lux, EditMode.Edit),
      RefrigeratedFreightWagon refrigerated => new EditRefrigeratedFreightWagonViewModel(refrigerated, EditMode.Edit),
      TankFreightWagon tank => new EditTankFreightWagonViewModel(tank, EditMode.Edit),
      _ => null
    };
    if (vm == null) return;

    var result = await ShowEditWagonDialog.Handle(vm);
    if (result != null)
    {
      SelectedWagon!.AssignFrom(result);
      await ApplyFilterAsync();
    }
  }

  /// <summary>
  /// Удаляет выбранный вагон.
  /// </summary>
  private async Task DeleteWagonAsync()
  {
    ViewModelBase? deleteViewModel = SelectedWagon switch
    {
      EconomyPassengerWagon economy => new EditEconomyPassengerWagonViewModel(economy, EditMode.Delete),
      LuxPassengerWagon lux => new EditLuxPassengerWagonViewModel(lux, EditMode.Delete),
      RefrigeratedFreightWagon refrigerated => new EditRefrigeratedFreightWagonViewModel(refrigerated, EditMode.Delete),
      TankFreightWagon tank => new EditTankFreightWagonViewModel(tank, EditMode.Delete),
      _ => null
    };

    if (deleteViewModel is null)
    {
      return;
    }

    var result = await ShowEditWagonDialog.Handle(deleteViewModel);
    if (result != null)
    {
      _allWagons.Remove(SelectedWagon!);
      await ApplyFilterAsync();
    }
  }

  /// <summary>
  /// Запускает асинхронную генерацию вагонов.
  /// </summary>
  private async Task GenerateTestWagonsAsync()
  {
    if (_currentFactory is null)
    {
      return;
    }

    IsGenerationInProgress = true;
    try
    {
      await RunWithProgressInteraction.Handle(RunGenerationAsync);
      await ApplyFilterAsync();
    }
    catch (OperationCanceledException)
    {
    }
    finally
    {
      IsGenerationInProgress = false;
    }
  }

  /// <summary>
  /// Генерирует 1 000 000 записей с пейсингом и обновлением прогресса.
  /// </summary>
  /// <param name="progress">Окно прогресса.</param>
  /// <param name="token">Токен отмены.</param>
  private async Task RunGenerationAsync(IProgressWindow progress, CancellationToken token)
  {
    const int total = 1_000_000;
    var minDuration = TimeSpan.FromSeconds(30);
    var maxDuration = TimeSpan.FromSeconds(60);
    var stopwatch = Stopwatch.StartNew();
    var random = new Random();

    var factories = new IFactory[]
    {
        new EconomyRefrigeratedFactory(),
        new LuxTankFactory()
    };

    progress.Initialize("Генерация вагонов", "Создание тестовых записей", "Стартуем…", total);
    var generated = new List<Wagon>(total);

    try
    {
      for (var index = 0; index < total; index++)
      {
        token.ThrowIfCancellationRequested();
        generated.Add(CreateRandomWagon(random, factories));

        var current = index + 1;
        if (current % _generationChunkSize == 0)
        {
          var subtitle = $"Создано {current:N0} из {total:N0}";
          progress.NextStep(_generationChunkSize, subtitle);

          var expectedElapsed = TimeSpan.FromTicks((long)(minDuration.Ticks * (double)current / total));
          var remainingBudget = maxDuration - stopwatch.Elapsed;
          var delay = expectedElapsed - stopwatch.Elapsed;

          if (delay > TimeSpan.Zero && remainingBudget > TimeSpan.Zero)
          {
            var pause = delay < remainingBudget ? delay : remainingBudget;
            if (pause > TimeSpan.Zero)
            {
              await Task.Delay(pause, token);
            }
          }
        }
      }

      stopwatch.Stop();

      _allWagons.AddRange(generated);
      await progress.CloseAsync();
    }
    catch (OperationCanceledException)
    {
      await progress.CloseAsync(parAutoCloseWindow: true, parSubtitle: "Отменено");
      throw;
    }
    finally
    {
      stopwatch.Stop();
    }
  }

  /// <summary>
  /// Генерирует случайный вагон, используя случайную фабрику из списка.
  /// </summary>
  /// <param name="random">Генератор случайных чисел.</param>
  /// <param name="factories">Список доступных фабрик.</param>
  /// <returns>Случайно заполненный вагон.</returns>
  private Wagon CreateRandomWagon(Random random, IFactory[] factories)
  {
    // Выбираем случайную фабрику
    var factory = factories[random.Next(factories.Length)];

    Wagon wagon = random.Next(0, 2) == 0
      ? factory.CreatePassengerWagon()
      : factory.CreateFreightWagon();

    wagon.Number = random.Next(1, 1000000);
    wagon.Weight = Math.Round(random.NextDouble() * 5000 + 1000, 2);

    if (wagon is EconomyPassengerWagon economy)
    {
      economy.Seats = random.Next(40, 60);
      economy.TicketPrice = Math.Round(random.NextDouble() * 3000 + 500, 2);
    }
    else if (wagon is LuxPassengerWagon lux)
    {
      lux.Seats = random.Next(20, 40);
      lux.HasPrivateCompartments = random.Next(0, 2) == 0;
    }
    else if (wagon is RefrigeratedFreightWagon fridge)
    {
      fridge.Capacity = Math.Round(random.NextDouble() * 4000 + 2000, 2);
      fridge.Temperature = Math.Round(random.NextDouble() * 40 - 20, 1);
    }
    else if (wagon is TankFreightWagon tank)
    {
      tank.Capacity = Math.Round(random.NextDouble() * 5000 + 3000, 2);
      tank.LiquidType = Pick(random, "Нефть", "Бензин", "Дизель", "Мазут", "Вода", "Спирт");
    }

    return wagon;
  }

  /// <summary>
  /// Возвращает случайный элемент из набора.
  /// </summary>
  /// <param name="random">Генератор.</param>
  /// <param name="values">Набор значений.</param>
  /// <returns>Случайное значение.</returns>
  private string Pick(Random random, params string[] values) => values[random.Next(values.Length)];

  #endregion
}
