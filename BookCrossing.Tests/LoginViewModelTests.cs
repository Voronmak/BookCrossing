using BookCrossing.Models;
using BookCrossing.Services;
using BookCrossing.ViewModels;
using Moq;
using System.Timers;
using Xunit;

namespace BookCrossing.Tests;

/// <summary>
/// Проверяет сценарии авторизации и обработку некорректного ввода
/// </summary>
public sealed class LoginViewModelTests
{
    /// <summary>
    /// Проверяет, что пустые учётные данные не передаются сервису авторизации
    /// </summary>
    [Fact]
    public void LoginCommand_WhenCredentialsAreEmpty_SetsValidationError()
    {
        var auth = new Mock<IAuthenticationService>(MockBehavior.Strict);
        var dialogs = new Mock<IDialogService>();
        var vm = new LoginViewModel(dialogs.Object, auth.Object) { Login = "  ", Password = "" };

        vm.LoginCommand.Execute(null);

        Assert.Equal("Введите логин и пароль!", vm.Error);
        auth.Verify(x => x.Authenticate(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    /// <summary>
    /// Проверяет граничные варианты пустого и состоящего из пробелов логина
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void LoginCommand_WhenLoginIsBlank_DoesNotCallAuthentication(string login)
    {
        var auth = new Mock<IAuthenticationService>(MockBehavior.Strict);
        var dialogs = new Mock<IDialogService>();
        var vm = new LoginViewModel(dialogs.Object, auth.Object) { Login = login, Password = "secret" };

        vm.LoginCommand.Execute(null);

        Assert.Equal("Введите логин и пароль!", vm.Error);
        auth.Verify(x => x.Authenticate(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    /// <summary>
    /// Проверяет, что неверные данные приводят к сообщению об ошибке
    /// </summary>
    [Fact]
    public void LoginCommand_WhenUserNotFound_SetsInvalidCredentialsError()
    {
        var auth = new Mock<IAuthenticationService>();
        auth.Setup(x => x.Authenticate("reader", "wrong")).Returns((User?)null);
        var dialogs = new Mock<IDialogService>();
        var vm = new LoginViewModel(dialogs.Object, auth.Object) { Login = " reader ", Password = "wrong" };

        vm.LoginCommand.Execute(null);

        Assert.Equal("Неверный логин или пароль!", vm.Error);
        dialogs.Verify(x => x.ShowMain(It.IsAny<User>()), Times.Never);
        auth.Verify(x => x.Authenticate("reader", "wrong"), Times.Once);
    }

    /// <summary>
    /// Проверяет, что исключение сервиса не приводит к аварийному завершению команды
    /// </summary>
    [Fact]
    public void LoginCommand_WhenAuthenticationThrows_ShowsErrorInViewModel()
    {
        var auth = new Mock<IAuthenticationService>();
        auth.Setup(x => x.Authenticate(It.IsAny<string>(), It.IsAny<string>()))
            .Throws(new InvalidOperationException("database unavailable"));
        var dialogs = new Mock<IDialogService>();
        var vm = new LoginViewModel(dialogs.Object, auth.Object) { Login = "reader", Password = "secret" };

        vm.LoginCommand.Execute(null);

        Assert.Contains("database unavailable", vm.Error);
        dialogs.Verify(x => x.ShowMain(It.IsAny<User>()), Times.Never);
    }

    /// <summary>
    /// Проверяет успешную авторизацию и передачу найденного пользователя главному окну
    /// </summary>
    [Fact]
    public void LoginCommand_WhenCredentialsAreValid_OpensMainWindow()
    {
        var user = new User { Id = 7, Login = "reader", Password = "hash", Email = "r@example.com", FullName = "Reader", IdRole = 1 };
        var auth = new Mock<IAuthenticationService>();
        auth.Setup(x => x.Authenticate("reader", "secret")).Returns(user);
        var dialogs = new Mock<IDialogService>();
        var vm = new LoginViewModel(dialogs.Object, auth.Object) { Login = "reader", Password = "secret" };

        vm.LoginCommand.Execute(null);

        Assert.Equal(string.Empty, vm.Error);
        dialogs.Verify(x => x.ShowMain(user), Times.Once);
    }
}
