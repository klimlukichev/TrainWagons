using System;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
using TrainWagons;
using UI.ViewModels.EditWagon;

namespace UI.Views.EditWagonModals;

/// <summary>
/// Окно для редактирования вагона-цистерны.
/// </summary>
public partial class EditTankFreightWagonWindow : ReactiveWindow<EditTankFreightWagonViewModel>
{
  /// <summary>
  /// Конструктор окна редактирования вагона-цистерны.
  /// </summary>
  public EditTankFreightWagonWindow()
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
  private void OnConfirm(TankFreightWagon? wagon)
  {
    if (wagon != null)
    {
      Close(wagon);
    }
  }
}
