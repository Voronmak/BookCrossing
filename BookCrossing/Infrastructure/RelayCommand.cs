using System.Windows.Input;
namespace BookCrossing.Infrastructure;

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> execute;
    private readonly Predicate<object?>? canExecute;
    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) 
    { 
        this.execute = execute ?? throw new ArgumentNullException(nameof(execute)); 
        this.canExecute = canExecute; 
    }

    public event EventHandler? CanExecuteChanged 
    { 
        add => CommandManager.RequerySuggested += value; 
        remove => CommandManager.RequerySuggested -= value; 
    }
    public bool CanExecute(object? p) => canExecute?.Invoke(p) ?? true; 
    public void Execute(object? p) => execute(p);
    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}