using System;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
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

    this.WhenActivated(disposables => disposables(ViewModel!.ConfirmCommand.Subscribe(Close)));

    this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(null);
  }
}
