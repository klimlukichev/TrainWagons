using Avalonia.ReactiveUI;
using ReactiveUI;
using System;
using System.Reactive.Disposables;
using UI.ViewModels;

namespace UI.Views;

/// <summary>
/// Окно для отображения сообщений об ошибках.
/// </summary>
public partial class ErrorWindow : ReactiveWindow<ErrorWindowViewModel>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ErrorWindow"/>.
    /// </summary>
    public ErrorWindow()
    {
        InitializeComponent();
        this.WhenActivated(parD =>
        {
            ViewModel?.CloseCommand.Subscribe(_ => Close()).DisposeWith(parD);
        });
    }
}