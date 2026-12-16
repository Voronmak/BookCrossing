using BookCrossing.Data;
using BookCrossing.Hash;
using BookCrossing.Infrastructure;
using BookCrossing.Models;
using BookCrossing.Services;
using System.Net.Mail;
using System.Text.RegularExpressions;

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
            string.IsNullOrWhiteSpace(enteredPassword) ||
            string.IsNullOrWhiteSpace(enteredConfirmation) ||
            string.IsNullOrWhiteSpace(enteredFullName) ||
            string.IsNullOrWhiteSpace(enteredEmail))
        {
            Error = "Заполните все поля!";
            return;
        }

        if (enteredLogin.Length < 3 || enteredLogin.Length > 30 ||
            !Regex.IsMatch(enteredLogin, @"^[a-zA-Z0-9_]+$"))
        {
            Error = "Логин должен содержать от 3 до 30 символов: латинские буквы, цифры или _.";
            return;
        }

        if (enteredPassword.Length < 6 || enteredPassword.Length > 100)
        {
            Error = "Пароль должен содержать от 6 до 100 символов!";
            return;
        }

        if (!string.Equals(enteredPassword, enteredConfirmation, StringComparison.Ordinal))
        {
            Error = "Пароли не совпадают!";
            return;
        }

        if (enteredFullName.Length > 100 ||
            !Regex.IsMatch(enteredFullName, @"^[\p{L}\s-]+$"))
        {
            Error = "ФИО должно содержать только буквы, пробелы и дефис!";
            return;
        }

        try
        {
            var mail = new MailAddress(enteredEmail);

            if (mail.Address != enteredEmail || enteredEmail.Length > 254)
            {
                Error = "Введите корректный адрес электронной почты!";
                return;
            }
        }
        catch (FormatException)
        {
            Error = "Введите корректный адрес электронной почты!";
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

            if (db.Users.Any(u => u.Email == enteredEmail))
            {
                Error = "Пользователь с таким email уже существует!";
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
