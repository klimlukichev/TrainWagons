using System;
using System.Reactive.Disposables;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
using UI.ViewModels.EditWagon;

namespace UI.Views.EditWagonModals;

/// <summary>
/// Окно для редактирования вагона с холодильником.
/// </summary>
public partial class EditRefrigeratedFreightWagonWindow : ReactiveWindow<EditRefrigeratedFreightWagonViewModel>
{
  /// <summary>
  /// Конструктор окна редактирования вагона с холодильником.
  /// </summary>
  public EditRefrigeratedFreightWagonWindow()
  {
    InitializeComponent();

    this.WhenActivated(disposables => disposables(ViewModel!.ConfirmCommand.Subscribe(Close)));

    this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(null);
  }
}
