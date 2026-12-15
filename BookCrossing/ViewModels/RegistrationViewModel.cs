using BookCrossing.Data;
using BookCrossing.Hash;
using BookCrossing.Infrastructure;
using BookCrossing.Models;
using BookCrossing.Services;

namespace BookCrossing.ViewModels;

public sealed class RegistrationViewModel : ViewModelBase
{
    private readonly IDialogService dialogs;
    private string login = string.Empty;
    private string password = string.Empty;
    private string confirmPassword = string.Empty;
    private string fullName = string.Empty;
    private string email = string.Empty;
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
    public string ConfirmPassword 
    { 
        get => confirmPassword; 
        set => SetProperty(ref confirmPassword, value); 
    }
    public string FullName 
    { 
        get => fullName; 
        set => SetProperty(ref fullName, value); 
    }
    public string Email 
    { 
        get => email; 
        set => SetProperty(ref email, value); 
    }
    public string Error 
    { 
        get => error; 
        set => SetProperty(ref error, value); 
    }

    public RelayCommand RegisterCommand { get; }
    public RelayCommand LoginCommand { get; }

    public RegistrationViewModel(IDialogService dialogs)
    {
        this.dialogs = dialogs;
        RegisterCommand = new RelayCommand(Register);
        LoginCommand = new RelayCommand(_ => this.dialogs.ShowLogin());
    }

    private void Register(object? parameter)
    {
        string enteredLogin = Login?.Trim() ?? string.Empty;
        string enteredPassword = Password ?? string.Empty;
        string enteredConfirmation = ConfirmPassword ?? string.Empty;
        string enteredFullName = FullName?.Trim() ?? string.Empty;
        string enteredEmail = Email?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(enteredLogin) ||
            string.IsNullOrEmpty(enteredPassword) ||
            string.IsNullOrEmpty(enteredConfirmation) ||
            string.IsNullOrWhiteSpace(enteredFullName) ||
            string.IsNullOrWhiteSpace(enteredEmail))
        {
            Error = "Заполните все поля!";
            return;
        }

        if (!string.Equals(enteredPassword, enteredConfirmation, StringComparison.Ordinal))
        {
            Error = "Пароли не совпадают!";
            return;
        }

        try
        {
            var db = AppDbContext.Instance;
            if (db.Users.Any(u => u.Login == enteredLogin))
            {
                Error = "Пользователь с таким логином уже существует!";
                return;
            }

            db.Users.Add(new User
            {
                Login = enteredLogin,
                Password = PasswordHash.HashPassword(enteredPassword),
                FullName = enteredFullName,
                Email = enteredEmail,
                IdRole = 1,
                RegistrationDate = DateTime.Now
            });

            db.SaveChanges();
            Error = string.Empty;
            dialogs.ShowMessage("Регистрация прошла успешно!", "Успех");
            dialogs.ShowLogin();
        }
        catch (Exception ex)
        {
            Error = "Ошибка при сохранении: " + ex.Message;
        }
    }
}
