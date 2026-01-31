using System;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
using UI.ViewModels.EditWagon;

namespace UI.Views.EditWagonModals;

/// <summary>
/// Окно для редактирования люкс вагона.
/// </summary>
public partial class EditLuxPassengerWagonWindow : ReactiveWindow<EditLuxPassengerWagonViewModel>
{
  /// <summary>
  /// Конструктор окна редактирования люкс вагона.
  /// </summary>
  public EditLuxPassengerWagonWindow()
  {
    InitializeComponent();

    this.WhenActivated(disposables => disposables(ViewModel!.ConfirmCommand.Subscribe(Close)));

    this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(null);
  }
}
