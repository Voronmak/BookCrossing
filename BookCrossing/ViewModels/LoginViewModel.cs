using BookCrossing.Data;
using BookCrossing.Hash;
using BookCrossing.Infrastructure;
using BookCrossing.Models;
using BookCrossing.Services;

namespace BookCrossing.ViewModels;

/// <summary>
/// Управляет вводом учётных данных и выполнением авторизации пользователя
/// </summary>
public sealed class LoginViewModel : ViewModelBase
{
    private readonly IDialogService dialogs;
    private readonly IAuthenticationService authentication;

    private string login = string.Empty;
    private string password = string.Empty;
    private string error = string.Empty;

    public string Login
    {
        get => login;
        set => SetProperty(ref login, value);
    }

    public string Password
    {
        get => password;
        set => SetProperty(ref password, value);
    }

    public string Error
    {
        get => error;
        set => SetProperty(ref error, value);
    }

    public RelayCommand LoginCommand { get; }
    public RelayCommand RegistrationCommand { get; }

    /// <summary>
    /// Выполняет вход операцию LoginViewModel, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public LoginViewModel(
        IDialogService dialogs,
        IAuthenticationService authentication)
    {
        this.dialogs = dialogs;
        this.authentication = authentication;

        Login = LastLoginStorage.Load();

        LoginCommand = new RelayCommand(Authenticate);
        RegistrationCommand = new RelayCommand(
            _ => this.dialogs.ShowRegistration());
    }

    /// <summary>
    /// Проверяет подлинность учётных данных операцию Authenticate,
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void Authenticate(object? parameter)
    {
        string enteredLogin = Login?.Trim() ?? string.Empty;
        string enteredPassword = Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(enteredLogin) ||
            string.IsNullOrEmpty(enteredPassword))
        {
            Error = "Введите логин и пароль!";
            return;
        }

        try
        {
            User? user = authentication.Authenticate(
                enteredLogin, enteredPassword);

            if (user == null)
            {
                Error = "Неверный логин или пароль!";
                return;
            }

            LastLoginStorage.Save(enteredLogin);

            Error = string.Empty;
            dialogs.ShowMain(user);
        }
        catch (Exception ex)
        {
            Error = "Ошибка при авторизации: " + ex.Message;
        }
    }
}
