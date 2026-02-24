using ReactiveUI;

namespace UI.ViewModels;

/// <summary>
/// ViewModel для окна отображения ошибки.
/// </summary>
public class ErrorWindowViewModel : ViewModelBase
{
    #region Объявление полей класса

    /// <summary>
    /// Текст сообщения об ошибке.
    /// </summary>
    private string _message;

    #endregion

    #region Объявление свойств класса

    /// <summary>
    /// Сообщение об ошибке.
    /// </summary>
    public string Message
    {
        get => _message;
        set => this.RaiseAndSetIfChanged(ref _message, value);
    }

    /// <summary>
    /// Заголовок окна.
    /// </summary>
    public string Title => "Ошибка";

    /// <summary>
    /// Команда закрытия (используется для привязки к кнопке OK).
    /// </summary>
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> CloseCommand { get; }

    #endregion

    #region Объявление конструкторов

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="parMessage">Сообщение об ошибке.</param>
    public ErrorWindowViewModel(string parMessage)
    {
        _message = parMessage;
        CloseCommand = ReactiveCommand.Create(() => { });
    }

    #endregion
}