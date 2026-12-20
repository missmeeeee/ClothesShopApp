using System.Windows.Input;

namespace ClothesShopApp.Commands;

public sealed class AsyncRelayCommand(
    Func<object?, Task> execute,
    Predicate<object?>? canExecute = null) : ICommand
{
    private bool _running;

    public bool CanExecute(object? parameter) =>
        !_running && (canExecute?.Invoke(parameter) ?? true);

    public async Task ExecuteAsync(object? parameter)
    {
        if (!CanExecute(parameter)) return;

        _running = true;
        try
        {
            CommandManager.InvalidateRequerySuggested();
            await execute(parameter);
        }
        finally
        {
            _running = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public async void Execute(object? parameter) => await ExecuteAsync(parameter);

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
