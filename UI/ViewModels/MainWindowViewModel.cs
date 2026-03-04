using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using ReactiveUI;
using TrainWagons;
using TrainWagons.Factory;
using UI.Models;
using UI.Services;
using UI.Services.Api;
using UI.ViewModels.EditWagon;

namespace UI.ViewModels;

/// <summary>
/// ViewModel для главного окна приложения, управляющая списком вагонов и их редактированием.
/// </summary>
public class MainWindowViewModel : ViewModelBase
{
  #region Поля

  /// <summary>
  /// Клиент для взаимодействия с API сервера.
  /// </summary>
  private readonly TrainWagonsApiClient _apiClient;

  /// <summary>
  /// Полный список вагонов без фильтрации.
  /// </summary>
  private List<Wagon> _allWagons = [];

  /// <summary>
  /// Отфильтрованное представление списка для отображения.
  /// </summary>
  private IReadOnlyList<Wagon> _filteredWagons = Array.Empty<Wagon>();

  /// <summary>
  /// Источник отмены фильтра.
  /// </summary>
  private CancellationTokenSource? _filterCts;

  /// <summary>
  /// Выбранный вагон в списке.
  /// </summary>
  private Wagon? _selectedWagon;

  /// <summary>
  /// Флаг, показывающий, что сейчас идёт занятость (загрузка/сохранение).
  /// </summary>
  private bool _isBusy;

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
  private string _filterSummary = "Фильтр: не установлен";

  /// <summary>
  /// Статус.
  /// </summary>
  private string _status = "Загрузка...";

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
  /// Флаг занятости.
  /// </summary>
  public bool IsBusy
  {
    get => _isBusy;
    private set
    {
      this.RaiseAndSetIfChanged(ref _isBusy, value);
      this.RaisePropertyChanged(nameof(CanEditOrDelete));
    }
  }

  /// <summary>
  /// Флаг, указывающий, можно ли редактировать или удалять выбранный вагон.
  /// </summary>
  public bool CanEditOrDelete => SelectedWagon != null && !IsBusy;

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
  /// Статус операции.
  /// </summary>
  public string Status
  {
    get => _status;
    private set => this.RaiseAndSetIfChanged(ref _status, value);
  }

  /// <summary>
  /// Взаимодействие для отображения диалога редактирования вагона.
  /// </summary>
  public Interaction<ViewModelBase, Wagon?> ShowEditWagonDialog { get; }

  /// <summary>
  /// Взаимодействие с модальным окном ошибки.
  /// </summary>
  public Interaction<ErrorWindowViewModel, Unit> ShowErrorDialog { get; }

  /// <summary>
  /// Команда для добавления пассажирского вагона (Эконом).
  /// </summary>
  public ReactiveCommand<Unit, Unit> AddPassengerWagonCommand { get; }

  /// <summary>
  /// Команда для добавления грузового вагона (Холодильник).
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
  /// Команда обновления списка.
  /// </summary>
  public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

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
    ShowErrorDialog = new Interaction<ErrorWindowViewModel, Unit>();

    var schemaPath = Path.Combine(AppContext.BaseDirectory, "TrainWagonsOpenApi.json");
    _apiClient = new TrainWagonsApiClient("http://127.0.0.1:5000", schemaPath);

    var canExecute = this.WhenAnyValue(x => x.IsBusy, busy => !busy);
    var canModify = this.WhenAnyValue(x => x.CanEditOrDelete);

    AddPassengerWagonCommand = ReactiveCommand.CreateFromTask(() => AddWagonAsync(new EconomyPassengerWagon()), canExecute);
    AddFreightWagonCommand = ReactiveCommand.CreateFromTask(() => AddWagonAsync(new RefrigeratedFreightWagon()), canExecute);

    EditCommand = ReactiveCommand.CreateFromTask(EditWagonAsync, canModify);
    DeleteCommand = ReactiveCommand.CreateFromTask(DeleteWagonAsync, canModify);
    RefreshCommand = ReactiveCommand.CreateFromTask(RefreshAsync, canExecute);
    ApplyFilterCommand = ReactiveCommand.CreateFromTask(ApplyFilterAsync, canExecute);
    ResetFilterCommand = ReactiveCommand.CreateFromTask(ResetFilterAsync, canExecute);

    _ = RefreshAsync();
  }

  #endregion

  #region Методы

  /// <summary>
  /// Обновление списка вагонов.
  /// </summary>
  private async Task RefreshAsync()
  {
    IsBusy = true;
    Status = "Загрузка списка...";
    LogClientAction("Запрос списка вагонов: GET /wagon/list");
    try
    {
      var response = await _apiClient.GetWagonsAsync(CancellationToken.None);
      if (!response.IsSuccess || response.Data is null)
      {
        Status = response.Error ?? "Не удалось загрузить данные";
        var errorMsg = response.Error ?? "Произошла неизвестная ошибка при загрузке данных.";
        await ShowErrorDialog.Handle(new ErrorWindowViewModel(errorMsg));
        return;
      }

      var previousSelected = SelectedWagon;
      _allWagons = response.Data.ToList();
      await ApplyFilterAsync();
      if (previousSelected != null)
      {
        SelectedWagon = _allWagons.FirstOrDefault(e => e.Id == previousSelected.Id);
      }
      Status = $"Загружено {_allWagons.Count:N0} записей";
    }
    finally
    {
      IsBusy = false;
    }
  }

  /// <summary>
  /// Применяет фильтр к текущему списку вагонов.
  /// </summary>
  private async Task ApplyFilterAsync()
  {
    _filterCts?.Cancel();
    var cts = new CancellationTokenSource();
    _filterCts = cts;

    var previousSelection = SelectedWagon;
    var typeFilter = TypeFilter;
    var hasMin = MinWeightFilter.HasValue;
    var hasMax = MaxWeightFilter.HasValue;
    var min = hasMin ? Math.Clamp(MinWeightFilter!.Value, FilterBounds.WeightMin, FilterBounds.WeightMax) : FilterBounds.WeightMin;
    var max = hasMax ? Math.Clamp(MaxWeightFilter!.Value, FilterBounds.WeightMin, FilterBounds.WeightMax) : FilterBounds.WeightMax;
    const double tolerance = 0.0001;

    try
    {
      var filtered = await Task.Run(() =>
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

        return query.ToList();
      }, cts.Token);

      await Dispatcher.UIThread.InvokeAsync(() =>
      {
        FilteredWagons = filtered;

        if (previousSelection != null && FilteredWagons.Contains(previousSelection))
        {
          SelectedWagon = previousSelection;
        }
        else
        {
          SelectedWagon = FilteredWagons.FirstOrDefault();
        }

        FilterSummary = BuildFilterSummary(_allWagons.Count, FilteredWagons.Count);
      });
    }
    catch (OperationCanceledException)
    {
    }
  }

  /// <summary>
  /// Строит строку с описанием фильтра.
  /// </summary>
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
  /// Добавляет новый вагон.
  /// </summary>
  private async Task AddWagonAsync(Wagon template)
  {
    var vm = CreateEditorViewModel(template, EditMode.Create);
    if (vm == null) return;

    vm.CommitAction = CreateWagonAction;

    var result = await ShowEditWagonDialog.Handle((ViewModelBase)vm);
    if (result != null)
    {
      await RefreshAsync();
      var created = _allWagons.FirstOrDefault(e => e.Id == result.Id);
      created ??= _allWagons.OrderByDescending(e => e.Id).FirstOrDefault();
      SelectedWagon = created ?? _allWagons.FirstOrDefault();
      Status = result.Id > 0 ? $"Добавлен вагон ID {result.Id}" : "Вагон создан";
    }
  }

  /// <summary>
  /// Редактирует выбранный вагон.
  /// </summary>
  private async Task EditWagonAsync()
  {
    if (SelectedWagon == null) return;
    
    var vm = CreateEditorViewModel(SelectedWagon, EditMode.Edit);
    if (vm == null) return;

    vm.CommitAction = UpdateWagonAction;

    var result = await ShowEditWagonDialog.Handle((ViewModelBase)vm);
    if (result != null)
    {
      await RefreshAsync();
      SelectedWagon = _allWagons.FirstOrDefault(e => e.Id == result.Id) ?? _allWagons.FirstOrDefault();
      Status = $"Обновлен вагон ID {result.Id}";
    }
  }

  /// <summary>
  /// Удаляет выбранный вагон.
  /// </summary>
  private async Task DeleteWagonAsync()
  {
    if (SelectedWagon == null) return;

    var vm = CreateEditorViewModel(SelectedWagon, EditMode.Delete);
    if (vm is null) return;

    vm.CommitAction = DeleteWagonAction;

    var result = await ShowEditWagonDialog.Handle((ViewModelBase)vm);
    if (result != null)
    {
      await RefreshAsync();
      SelectedWagon = _allWagons.FirstOrDefault();
      Status = "Вагон удалён";
    }
  }

  private static IEditWagonViewModel? CreateEditorViewModel(Wagon wagon, EditMode mode)
  {
    return wagon switch
    {
      EconomyPassengerWagon economy => new EditEconomyPassengerWagonViewModel(economy, mode),
      LuxPassengerWagon lux => new EditLuxPassengerWagonViewModel(lux, mode),
      RefrigeratedFreightWagon refrigerated => new EditRefrigeratedFreightWagonViewModel(refrigerated, mode),
      TankFreightWagon tank => new EditTankFreightWagonViewModel(tank, mode),
      _ => null
    };
  }

  private async Task<string?> CreateWagonAction(Wagon wagon)
  {
    IsBusy = true;
    LogClientAction($"Отправка создания: POST /wagon; Тип={wagon.TypeName}; Номер={wagon.Number}");
    try
    {
      var apiResult = await _apiClient.CreateAsync(wagon, CancellationToken.None);
      if (!apiResult.IsSuccess || apiResult.Data is null)
      {
        return apiResult.Error ?? "Не удалось создать вагон";
      }
      return null;
    }
    finally
    {
      IsBusy = false;
    }
  }

  private async Task<string?> UpdateWagonAction(Wagon wagon)
  {
    IsBusy = true;
    LogClientAction($"Отправка обновления: PUT /wagon/{wagon.Id}; Тип={wagon.TypeName}; Номер={wagon.Number}");
    try
    {
      var apiResult = await _apiClient.UpdateAsync(wagon, CancellationToken.None);
      if (!apiResult.IsSuccess || apiResult.Data is null)
      {
        return apiResult.Error ?? "Не удалось обновить вагон";
      }
      return null;
    }
    finally
    {
      IsBusy = false;
    }
  }

  private async Task<string?> DeleteWagonAction(Wagon wagon)
  {
    IsBusy = true;
    LogClientAction($"Отправка удаления: DELETE /wagon/{wagon.Id}; Тип={wagon.TypeName}; Номер={wagon.Number}");
    try
    {
      var apiResult = await _apiClient.DeleteAsync(wagon, CancellationToken.None);
      if (!apiResult.IsSuccess)
      {
        return apiResult.Error ?? "Не удалось удалить вагон";
      }
      return null;
    }
    finally
    {
      IsBusy = false;
    }
  }

  /// <summary>
  /// Логирование действий клиента.
  /// </summary>
  private static void LogClientAction(string parMessage)
  {
    UiLogger.LogUserAction("ACTION", parMessage);
  }

  #endregion
}