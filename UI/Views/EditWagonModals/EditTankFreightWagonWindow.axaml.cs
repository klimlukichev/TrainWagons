using System;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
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

    this.WhenActivated(disposables => disposables(ViewModel!.ConfirmCommand.Subscribe(Close)));

    this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(null);
  }
}
