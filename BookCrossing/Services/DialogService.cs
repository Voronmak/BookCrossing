using System.Windows;
using Microsoft.Win32;
using BookCrossing.Models;
using BookCrossing.Windows;
using BookCrossing.ViewModels;
namespace BookCrossing.Services;

/// <summary>
/// Инкапсулирует показ окон, 
/// сообщений и диалогов приложения
/// </summary>
public sealed class DialogService : IDialogService
{
    /// <summary>
    /// Отображает операцию ShowMessage, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public void ShowMessage(string m, string t = "Информация") => MessageBox.Show(m, t, MessageBoxButton.OK, MessageBoxImage.Information);
    
    /// <summary>
    /// Подтверждает операцию Confirm, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public bool Confirm(string m, string t = "Подтверждение") => MessageBox.Show(m, t, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    
    /// <summary>
    /// Выбирает операцию SelectImage, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public string? SelectImage()
    {
        var d = new OpenFileDialog
        {
            Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
        };
        return d.ShowDialog() == true ? d.FileName : null;
    }

    /// <summary>
    /// Отображает операцию ShowAddBook, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public bool ShowAddBook(User user)
    {
        var window = new AddBookWindow
        {
            DataContext = new AddBookViewModel(
                user,
                this,
                new BookService()),

            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        return window.ShowDialog() == true;
    }

    /// <summary>
    /// Отображает операцию ShowAddReview, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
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

    /// <summary>
    /// Заменяет операцию Replace, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void Replace(Window next)
    {
        var old = Application.Current.MainWindow;
        Application.Current.MainWindow = next;
        next.Show();
        if (old != null && old != next)
            old.Close();
    }

    /// <summary>
    /// Отображает операцию ShowLogin, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public void ShowLogin() =>
    Replace(new LoginWindow
    {
        DataContext = new LoginViewModel(
            this,
            new AuthenticationService())
    });

    /// <summary>
    /// Отображает операцию ShowRegistration, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public void ShowRegistration()
    {
        Replace(new RegistrationWindow
        {
            DataContext = new RegistrationViewModel(
                this,
                new RegistrationService())
        });
    }

    /// <summary>
    /// Отображает операцию ShowMain, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public void ShowMain(User u) =>
        Replace(new MainWindow
        {
            DataContext = new MainViewModel(
                u,
                this,
                new BookService(),
                new UserService(),
                new ExchangeService(),
                new HistoryService(),
                new NotificationService(),
                new ReviewService())
        });

    /// <summary>
    /// Закрывает операцию CloseCurrent,
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public void CloseCurrent()
    {
        var active = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (active != null && active != Application.Current.MainWindow)
            active.Close();
    }

    /// <summary>
    /// Открывает модальное окно с информацией о курсовом проекте
    /// </summary>
    public void ShowAbout()
    {
        var window = new AboutWindow
        {
            DataContext = new AboutViewModel(this),
            Owner = Application.Current.MainWindow
        };

        window.ShowDialog();
    }
}