using System.Windows;
using BookCrossing.Services;
using BookCrossing.ViewModels;
using BookCrossing.Windows;
using BookCrossing.Data;
using BookCrossing.Hash;
namespace BookCrossing;

/// <summary>
/// Запускает приложение, настраивает базовые данные 
/// и открывает окно авторизации
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Обрабатывает событие операцию OnStartup, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    protected override void OnStartup(StartupEventArgs e) 
    { base.OnStartup(e); 
        var db = AppDbContext.Instance;
        var dialogs = new DialogService();
        db.Database.EnsureCreated(); 
        if (!db.Roles.Any()) 
        { 
            db.Roles.Add(new Models.Role { Name = "guest" });
            db.Roles.Add(new Models.Role { Name = "Admin" });
            db.Users.Add(new Models.User { Login = "admin", Password = PasswordHash.HashPassword("123"), Email = "admin@gmail.com", FullName = "Admin", IdRole = 2, Rating = 5, RegistrationDate = DateTime.Now });
            db.SaveChanges(); }
        var view = new LoginWindow
        {
            DataContext = new LoginViewModel(
        dialogs, new AuthenticationService())};

        MainWindow = view; view.Show(); 
    }
}
