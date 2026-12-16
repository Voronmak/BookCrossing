using System;
using System.Linq;
using System.Windows;
using BookCrossing.Data;
using BookCrossing.Infrastructure;
using BookCrossing.Models;
using BookCrossing.Services;

namespace BookCrossing.ViewModels;

/// <summary>
/// Управляет созданием отзыва о пользователе.
/// </summary>
public sealed class AddReviewViewModel : ViewModelBase
{
    private readonly User author;
    private readonly User recipient;
    private readonly HistoryRecord history;
    private readonly IDialogService dialogs;
    private int rating = 5;
    private string comment = string.Empty;

    public int Rating { get => rating; set => SetProperty(ref rating, value); }
    public string Comment { get => comment; set => SetProperty(ref comment, value); }
    public int[] Ratings { get; } = { 5, 4, 3, 2, 1 };
    public RelayCommand SendCommand { get; }
    public RelayCommand CancelCommand { get; }

    /// <summary>
    /// Добавляет операцию AddReviewViewModel, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public AddReviewViewModel(User author, User recipient, HistoryRecord history, IDialogService dialogs)
    {
        this.author = author;
        this.recipient = recipient;
        this.history = history;
        this.dialogs = dialogs;
        SendCommand = new(_ => Send());
        CancelCommand = new(_ => dialogs.CloseCurrent());
    }

    /// <summary>
    /// Выполняет операцию Send, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void Send()
    {
        if (Rating < 1 || Rating > 5)
        {
            dialogs.ShowMessage("Выберите оценку от 1 до 5.", "Проверка данных");
            return;
        }
        if (string.IsNullOrWhiteSpace(Comment))
        {
            dialogs.ShowMessage("Напишите комментарий к обмену.", "Проверка данных");
            return;
        }

        try
        {
            var db = AppDbContext.Instance;
            bool alreadyReviewed = db.Reviews.Any(x =>
                x.IdHistoryRecord == history.Id && x.IdAuthor == author.Id);
            if (alreadyReviewed)
            {
                dialogs.ShowMessage("Вы уже оставили отзыв по этому обмену.", "Отзыв уже существует");
                return;
            }

            db.Reviews.Add(new Review
            {
                IdAuthor = author.Id,
                IdRecipient = recipient.Id,
                IdHistoryRecord = history.Id,
                Rating = Rating,
                Comment = Comment.Trim(),
                CreationDate = DateTime.Now
            });
            db.SaveChanges();

            var ratings = db.Reviews.Where(x => x.IdRecipient == recipient.Id)
                .Select(x => x.Rating).ToList();
            var dbRecipient = db.Users.Find(recipient.Id);
            if (dbRecipient != null && ratings.Count > 0)
            {
                dbRecipient.Rating = ratings.Average();
                db.SaveChanges();
            }

            dialogs.ShowMessage("Отзыв успешно отправлен!", "Успех");
            var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            if (window != null) window.DialogResult = true;
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Не удалось сохранить отзыв: " + ex.Message, "Ошибка");
        }
    }
}