using BookCrossing.Data;
using BookCrossing.Hash;
using BookCrossing.Infrastructure;
using BookCrossing.Models;
using BookCrossing.Services;

namespace BookCrossing.ViewModels;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly IDialogService dialogs;
    private string login = string.Empty;
    private string password = string.Empty;
    private string error = string.Empty;

    public string Login { get => login; set => SetProperty(ref login, value); }
    public string Password { get => password; set => SetProperty(ref password, value); }
    public string Error { get => error; set => SetProperty(ref error, value); }

    public RelayCommand LoginCommand { get; }
    public RelayCommand RegistrationCommand { get; }

    public LoginViewModel(IDialogService dialogs)
    {
        this.dialogs = dialogs;
        LoginCommand = new RelayCommand(Authenticate);
        RegistrationCommand = new RelayCommand(_ => this.dialogs.ShowRegistration());
    }

    private void Authenticate(object? parameter)
    {
        string enteredLogin = Login?.Trim() ?? string.Empty;
        string enteredPassword = Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(enteredLogin) || string.IsNullOrEmpty(enteredPassword))
        {
            Error = "Введите логин и пароль!";
            return;
        }

        try
        {
            string hash = PasswordHash.HashPassword(enteredPassword);
            User? user = AppDbContext.Instance.Users.FirstOrDefault(
                u => u.Login == enteredLogin && u.Password == hash);

            if (user is null)
            {
                Error = "Неверный логин или пароль!";
                return;
            }

            Error = string.Empty;
            dialogs.ShowMain(user);
        }
        catch (Exception ex)
        {
            Error = "Ошибка при подключении к базе данных: " + ex.Message;
        }
    }
}
