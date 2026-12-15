using System.Windows.Input;

namespace RetroPlayer.Jupiter203.ViewModels;

/// <summary>
/// Parameterless command relaying its execution and evaluation logic to delegates.
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// Determines whether the command can execute in its current state.
    /// </summary>
    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    /// <summary>
    /// Executes the command logic.
    /// </summary>
    public void Execute(object? parameter) => _execute();
}

/// <summary>
/// Strongly-typed generic command relaying execution and evaluation logic to delegates.
/// </summary>
public sealed class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Func<T?, bool>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// Determines whether the generic command can execute in its current state.
    /// </summary>
    public bool CanExecute(object? parameter) => parameter is T typed ? (_canExecute?.Invoke(typed) ?? true) : (_canExecute?.Invoke(default) ?? true);

    /// <summary>
    /// Executes the command logic with the typed parameter.
    /// </summary>
    public void Execute(object? parameter)
    {
        if (parameter is T typed)
        {
            _execute(typed);
            return;
        }

        _execute(default);
    }
}