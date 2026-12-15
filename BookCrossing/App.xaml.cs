using System.Windows;
using BookCrossing.Services;
using BookCrossing.ViewModels;
using BookCrossing.Windows;
using BookCrossing.Data;
namespace BookCrossing;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e) 
    { base.OnStartup(e); 
        var db = AppDbContext.Instance; 
        db.Database.EnsureCreated(); 
        if (!db.Roles.Any()) 
        { 
            db.Roles.Add(new Models.Role { Name = "guest" }); 
            db.SaveChanges(); } var view = new LoginWindow 
            { DataContext = new LoginViewModel(new DialogService()) };
        MainWindow = view; view.Show(); 
    }
}
