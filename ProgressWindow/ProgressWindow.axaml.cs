using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using ProgressWindow.ViewModels;

namespace ProgressWindow;

/// <summary>
/// Окно прогресса с поддержкой отмены и авто-закрытия.
/// </summary>
public partial class ProgressWindow : Window, IProgressWindow
{
  private readonly ProgressWindowViewModel _viewModel = new();
  private readonly CancellationTokenSource _cts = new();
  private readonly DateTime _openedAt = DateTime.UtcNow;
  private readonly TimeSpan _minimumVisible = TimeSpan.FromMilliseconds(500);
  private bool _isCompleted;

  /// <summary>
  /// Создаёт окно прогресса.
  /// </summary>
  public ProgressWindow()
  {
    InitializeComponent();
    DataContext = _viewModel;

    _viewModel.CancelRequested += (_, _) => RequestCancel();
    _viewModel.CloseRequested += (_, _) => Close();

    Closing += OnClosing;
  }

  /// <inheritdoc />
  public CancellationToken Token => _cts.Token;

  /// <summary>
  /// Запускает работу с прогрессом внутри окна, управляя токенами и закрытием.
  /// </summary>
  /// <param name="parOwner">Окно-владелец.</param>
  /// <param name="parWork">Работа, которая обновляет прогресс.</param>
  /// <param name="parExternalCancellation">Внешний токен отмены.</param>
  public async Task RunAsync(Window parOwner, Func<IProgressWindow, CancellationToken, Task> parWork, CancellationToken parExternalCancellation = default)
  {
    ArgumentNullException.ThrowIfNull(parOwner);
    ArgumentNullException.ThrowIfNull(parWork);

    using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token, parExternalCancellation);
    using var registration = linkedCts.Token.Register(RequestCancel);

    var workTask = Task.Run(() => parWork(this, linkedCts.Token), linkedCts.Token);
    var showTask = ShowDialog(parOwner);
    var canceled = false;

    try
    {
      await workTask;
    }
    catch (OperationCanceledException)
    {
      canceled = true;
    }
    catch
    {
      await Dispatcher.UIThread.InvokeAsync(() => _viewModel.SwitchToCompletionState("Ошибка"));
    }
    finally
    {
      await Dispatcher.UIThread.InvokeAsync(() =>
      {
        if (IsVisible)
        {
          Close();
        }
      });
    }

    await showTask;

    if (canceled)
    {
      throw new OperationCanceledException();
    }
  }

  /// <inheritdoc />
  public void Initialize(string parTitle, string parCaption, string? parSubtitle, double parMaxProgress)
  {
    Dispatcher.UIThread.Post(() =>
    {
      _viewModel.Title = parTitle;
      _viewModel.Caption = parCaption;
      _viewModel.Subtitle = parSubtitle ?? "Старт…";
      _viewModel.UpdateProgress(0, parMaxProgress, _viewModel.Subtitle);
    });
  }

  /// <inheritdoc />
  public void NextStep(double parStep = 1, string? parSubtitle = null)
  {
    Dispatcher.UIThread.Post(() =>
    {
      var updatedValue = _viewModel.ProgressValue + parStep;
      _viewModel.UpdateProgress(updatedValue, _viewModel.ProgressMax, parSubtitle ?? _viewModel.Subtitle);
    });
  }

  /// <inheritdoc />
  public async Task CloseAsync(bool parAutoCloseWindow = true, string? parSubtitle = null)
  {
    _isCompleted = true;
    await Dispatcher.UIThread.InvokeAsync(() => _viewModel.SwitchToCompletionState(parSubtitle ?? "Завершено"));

    var elapsed = DateTime.UtcNow - _openedAt;
    var remaining = _minimumVisible - elapsed;
    if (remaining > TimeSpan.Zero)
    {
      await Task.Delay(remaining);
    }

    if (parAutoCloseWindow)
    {
      await Dispatcher.UIThread.InvokeAsync(Close);
    }
  }

  private void RequestCancel()
  {
    if (_cts.IsCancellationRequested)
    {
      return;
    }

    _viewModel.ShowCancellationRequest();
    _cts.Cancel();
  }

  private void OnClosing(object? sender, WindowClosingEventArgs e)
  {
    if (_isCompleted)
    {
      return;
    }

    e.Cancel = true;
    RequestCancel();
  }
}
