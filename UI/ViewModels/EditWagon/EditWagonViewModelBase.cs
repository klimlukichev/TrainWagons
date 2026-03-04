using System;
using System.Collections.Generic;
using System.Reactive;
using System.Threading.Tasks;
using ReactiveUI;
using TrainWagons;
using UI.Models;

namespace UI.ViewModels.EditWagon;

/// <summary>
/// Интерфейс для взаимодействия с ViewModel редактирования вагона.
/// </summary>
public interface IEditWagonViewModel
{
  /// <summary>
  /// Действие сохранения/удаления, возвращающее ошибку или null.
  /// </summary>
  Func<Wagon, Task<string?>>? CommitAction { get; set; }
}

/// <summary>
/// Базовый VM для диалогов редактирования вагона с общей валидацией.
/// </summary>
public abstract class EditWagonViewModelBase<T> : ViewModelBase, IEditWagonViewModel where T : Wagon
{
  #region Объявление полей класса

  /// <summary>
  /// Сообщение об ошибке валидации.
  /// </summary>
  private string? _error;

  #endregion

  #region Объявление конструкторов

  /// <summary>
  /// Создаёт базовую ViewModel.
  /// </summary>
  /// <param name="parSource">Исходный вагон или null.</param>
  /// <param name="parMode">Режим работы диалога.</param>
  protected EditWagonViewModelBase(T? parSource, EditMode parMode)
  {
    Editable = parSource != null ? (T)parSource.Clone() : CreateNewInstance();
    Mode = parMode;

    ConfirmCommand = ReactiveCommand.CreateFromTask(Confirm);
    CancelCommand = ReactiveCommand.Create(() => { });
  }

  #endregion

  #region Объявление свойств класса

  /// <summary>
  /// Вагон, редактируемый в диалоге.
  /// </summary>
  public T Editable { get; }

  /// <summary>
  /// Режим работы диалога.
  /// </summary>
  public EditMode Mode { get; }

  /// <summary>
  /// Сообщение об ошибке валидации.
  /// </summary>
  public string? Error
  {
    get => _error;
    private set => this.RaiseAndSetIfChanged(ref _error, value);
  }

  /// <summary>
  /// Показывать ли поле ID.
  /// </summary>
  public bool ShowId => Mode != EditMode.Create && Mode != EditMode.InitializePrototype;

  /// <summary>
  /// Флаг доступности полей.
  /// </summary>
  public bool IsReadOnly => Mode == EditMode.Delete;

  /// <summary>
  /// Заголовок окна.
  /// </summary>
  public string Title => Mode switch
  {
    EditMode.Create => $"Создание {TypeDisplayName}",
    EditMode.Edit => $"Изменение {TypeDisplayName}",
    EditMode.Delete => $"Удаление {TypeDisplayName}",
    _ => TypeDisplayName
  };

  /// <summary>
  /// Подпись действия.
  /// </summary>
  public string ActionButtonText => Mode switch
  {
    EditMode.Create => "Создать",
    EditMode.Edit => "Сохранить",
    EditMode.Delete => "Удалить",
    _ => "OK"
  };

  /// <summary>
  /// Команда подтверждения.
  /// </summary>
  public ReactiveCommand<Unit, T?> ConfirmCommand { get; protected set; }

  /// <summary>
  /// Команда отмены.
  /// </summary>
  public ReactiveCommand<Unit, Unit> CancelCommand { get; }

  /// <summary>
  /// Действие сохранения/удаления, возвращающее ошибку или null.
  /// </summary>
  public Func<Wagon, Task<string?>>? CommitAction { get; set; }

  /// <summary>
  /// Текстовое имя типа для заголовка.
  /// </summary>
  protected abstract string TypeDisplayName { get; }

  #endregion

  #region Объявление методов и обработчиков событий

  /// <summary>
  /// Создаёт новый экземпляр для режима создания.
  /// </summary>
  /// <returns>Новый вагон.</returns>
  protected abstract T CreateNewInstance();

  /// <summary>
  /// Подтверждение действий диалога.
  /// </summary>
  /// <returns>Вагон или null в случае ошибки.</returns>
  private async Task<T?> Confirm()
  {
    if (Mode == EditMode.Delete)
    {
      if (CommitAction != null)
      {
        var err = await CommitAction(Editable);
        if (!string.IsNullOrEmpty(err))
        {
          Error = err;
          return null;
        }
      }
      Error = null;
      return Editable;
    }

    var errors = ValidateWagon();
    if (errors.Count > 0)
    {
      Error = string.Join(Environment.NewLine, errors);
      return null;
    }

    if (CommitAction != null)
    {
      var err = await CommitAction(Editable);
      if (!string.IsNullOrEmpty(err))
      {
        Error = err;
        return null;
      }
    }

    Error = null;
    return Editable;
  }

  /// <summary>
  /// Валидация вагона.
  /// </summary>
  /// <returns>Список ошибок.</returns>
  protected virtual List<string> ValidateWagon()
  {
    var requireId = Mode != EditMode.Create && Mode != EditMode.InitializePrototype;
    return WagonValidator.Validate(Editable, requireId);
  }

  #endregion
}