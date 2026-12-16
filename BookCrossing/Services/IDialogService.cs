using BookCrossing.Models;
namespace BookCrossing.Services;

/// <summary>
/// Представляет тип IDialogService и содержит связанную с ним логику приложения
/// </summary>
public interface IDialogService 
{
    void ShowMessage(string message, string title = "Информация");
    bool Confirm(string message, string title = "Подтверждение");
    string? SelectImage();
    bool ShowAddBook(User user);
    bool ShowAddReview(User author, User recipient, HistoryRecord history);
    void ShowLogin();
    void ShowRegistration();
    void ShowMain(User user);
    void CloseCurrent();
    void ShowAbout();
}