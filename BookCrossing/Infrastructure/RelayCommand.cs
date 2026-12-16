using System.Windows.Input;
namespace BookCrossing.Infrastructure;

/// <summary>
/// Реализует ICommand для связывания действий интерфейса с логикой ViewModel
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> execute;
    private readonly Predicate<object?>? canExecute;
    /// <summary>
    /// Выполняет операцию RelayCommand, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    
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

    /// <summary>
    /// Определяет возможность операции CanExecute,
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public bool CanExecute(object? p) => canExecute?.Invoke(p) ?? true;

    /// <summary>
    /// Выполняет операцию Execute, обеспечивая соответствующую функцию приложения
    /// </summary>
    public void Execute(object? p) => execute(p);

    /// <summary>
    /// Вызывает операцию RaiseCanExecuteChanged, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}