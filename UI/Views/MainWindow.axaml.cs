using System;
using System.Reactive;
using System.Reactive.Disposables;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ProgressWindow;
using ReactiveUI;
using TrainWagons;
using UI.ViewModels;
using UI.ViewModels.EditWagon;
using UI.Views.EditWagonModals;

namespace UI.Views;

/// <summary>
/// Главное окно приложения, содержащее управление железнодорожными вагонами.
/// </summary>
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
  #region Конструкторы

  /// <summary>
  /// Конструктор главного окна.
  /// </summary>
  public MainWindow()
  {
    InitializeComponent();

    this.WhenActivated(disposables =>
    {
      ViewModel!.ShowEditWagonDialog.RegisterHandler(DoShowDialogAsync).DisposeWith(disposables);
      ViewModel!.RunWithProgressInteraction.RegisterHandler(HandleProgressAsync).DisposeWith(disposables);
    });
  }

  #endregion

  #region Методы

  /// <summary>
  /// Асинхронно отображает окно редактирования вагона в зависимости от типа вагона.
  /// </summary>
  /// <param name="interaction">Контекст взаимодействия для отображения окна редактирования.</param>
  /// <returns>Задача, которая завершится, когда окно будет закрыто.</returns>
  private async Task DoShowDialogAsync(IInteractionContext<ViewModelBase, Wagon?> interaction)
  {
    Window? dialog = interaction.Input switch
    {
      EditEconomyPassengerWagonViewModel vm => new EditEconomyPassengerWagonWindow { DataContext = vm },
      EditLuxPassengerWagonViewModel vm => new EditLuxPassengerWagonWindow { DataContext = vm },
      EditRefrigeratedFreightWagonViewModel vm => new EditRefrigeratedFreightWagonWindow { DataContext = vm },
      EditTankFreightWagonViewModel vm => new EditTankFreightWagonWindow { DataContext = vm },
      _ => null
    };

    if (dialog is null)
    {
      interaction.SetOutput(null);
      return;
    }

    var result = await dialog.ShowDialog<Wagon?>(this);
    interaction.SetOutput(result);
  }

  /// <summary>
  /// Обработчик для запуска окна прогресса.
  /// </summary>
  /// <param name="interaction">Контекст взаимодействия.</param>
  private async Task HandleProgressAsync(IInteractionContext<Func<IProgressWindow, CancellationToken, Task>, Unit> interaction)
  {
    var progressWindow = new ProgressWindow.ProgressWindow();
    await progressWindow.RunAsync(this, interaction.Input);
    interaction.SetOutput(Unit.Default);
  }

  #endregion
}