using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace BookCrossing.Infrastructure;

/// <summary>
/// Предоставляет базовые механизмы уведомления интерфейса об изменении свойств
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    /// <summary>
    /// Обрабатывает событие OnPropertyChanged, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null) 
    { 
        if (EqualityComparer<T>.Default.Equals(field, value)) 
            return false; 
        field = value; 
        OnPropertyChanged(name); 
        return true; 
    }
}