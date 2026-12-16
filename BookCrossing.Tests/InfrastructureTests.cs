using BookCrossing.Hash;
using BookCrossing.Infrastructure;
using Xunit;

namespace BookCrossing.Tests;

/// <summary>
/// Проверяет инфраструктурные компоненты и граничные условия их работы
/// </summary>
public sealed class InfrastructureTests
{
    /// <summary>
    /// Проверяет, что одинаковые пароли преобразуются в одинаковый SHA-256-хеш
    /// </summary>
    [Fact]
    public void HashPassword_ForSameInput_ReturnsSameHash()
    {
        Assert.Equal(PasswordHash.HashPassword("Book123"), PasswordHash.HashPassword("Book123"));
    }

    /// <summary>
    /// Проверяет, что пустая строка также корректно хешируется
    /// </summary>
    [Fact]
    public void HashPassword_ForEmptyString_ReturnsNonEmptyHash()
    {
        Assert.False(string.IsNullOrWhiteSpace(PasswordHash.HashPassword(string.Empty)));
    }

    /// <summary>
    /// Проверяет выброс исключения при передаче null вместо пароля
    /// </summary>
    [Fact]
    public void HashPassword_ForNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => PasswordHash.HashPassword(null!));
    }

    /// <summary>
    /// Проверяет выполнение команды и результат CanExecute при запрете выполнения
    /// </summary>
    [Fact]
    public void RelayCommand_RespectsCanExecutePredicate()
    {
        var executed = false;
        var command = new RelayCommand(_ => executed = true, _ => false);

        Assert.False(command.CanExecute(null));
        Assert.False(executed);
    }

    /// <summary>
    /// Проверяет, что команда выполняет переданное действие, если выполнение разрешено
    /// </summary>
    [Fact]
    public void RelayCommand_Execute_InvokesAction()
    {
        var executed = false;
        var command = new RelayCommand(_ => executed = true);

        command.Execute(null);

        Assert.True(executed);
    }
}
