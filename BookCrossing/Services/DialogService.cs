using System.Windows;
using Microsoft.Win32;
using BookCrossing.Models;
using BookCrossing.Windows;
using BookCrossing.ViewModels;
namespace BookCrossing.Services;

public sealed class DialogService : IDialogService
{
    public void ShowMessage(string m, string t = "Информация") => MessageBox.Show(m, t, MessageBoxButton.OK, MessageBoxImage.Information);
    public bool Confirm(string m, string t = "Подтверждение") => MessageBox.Show(m, t, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    public string? SelectImage() 
    { 
        var d = new OpenFileDialog 
        { 
            Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" 
        };
        return d.ShowDialog() == true ? d.FileName : null; 
    }
    
    public bool ShowAddBook(User u) 
    { 
        var v = new AddBookWindow 
    { 
            DataContext = new AddBookViewModel(u, this), 
            Owner = Application.Current.MainWindow 
        }; 
        return v.ShowDialog() == true; 
    }

    public bool ShowAddReview(User author, User recipient, HistoryRecord history)
    {
        var vm = new AddReviewViewModel(author, recipient, history, this);

        var window = new AddReviewWindow
        {
            DataContext = vm,
            Owner = Application.Current.MainWindow
        };

        return window.ShowDialog() == true;
    }

    private void Replace(Window next) 
    { 
        var old = Application.Current.MainWindow; 
        Application.Current.MainWindow = next; 
        next.Show(); 
        if (old != null && old != next) 
            old.Close(); 
    }
    
    public void ShowLogin() => Replace(new LoginWindow { DataContext = new LoginViewModel(this) });
    
    public void ShowRegistration() => Replace(new RegistrationWindow { DataContext = new RegistrationViewModel(this) });
    
    public void ShowMain(User u) => Replace(new MainWindow { DataContext = new MainViewModel(u, this) });
    
    public void CloseCurrent() 
    { 
        var active = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (active != null && active != Application.Current.MainWindow) 
            active.Close(); 
    }

}