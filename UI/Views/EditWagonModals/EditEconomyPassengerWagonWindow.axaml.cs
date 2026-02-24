using System;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
using TrainWagons;
using UI.ViewModels.EditWagon;

namespace UI.Views.EditWagonModals;

/// <summary>
/// Окно для редактирования эконом вагона.
/// </summary>
public partial class EditEconomyPassengerWagonWindow : ReactiveWindow<EditEconomyPassengerWagonViewModel>
{
  /// <summary>
  /// Конструктор окна редактирования эконом вагона.
  /// </summary>
  public EditEconomyPassengerWagonWindow()
  {
    InitializeComponent();

    this.WhenActivated(disposables =>
    {
      if (ViewModel == null) return;

      ViewModel.ConfirmCommand
        .Subscribe(OnConfirm)
        .DisposeWith(disposables);

      ViewModel.CancelCommand
        .Subscribe(_ => Close(null))
        .DisposeWith(disposables);
    });
  }

  /// <summary>
  /// Обрабатывает событие подтверждения из ViewModel.
  /// </summary>
  /// <param name="wagon">Вагон, если подтверждение успешно.</param>
  private void OnConfirm(EconomyPassengerWagon? wagon)
  {
    if (wagon != null)
    {
      Close(wagon);
    }
  }
}
