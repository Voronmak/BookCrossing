using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BookCrossing.Infrastructure;
using BookCrossing.Services;
using BookCrossing.Data;
using BookCrossing.Models;

namespace BookCrossing.ViewModels;

/// <summary>
/// Состояние главного окна и команды управления библиотекой и обменами.
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    public int TotalExchanges { get; private set; }

    public int BooksReceived { get; private set; }

    public int BooksGiven { get; private set; }

    private readonly IDialogService dialogs;

    private ObservableCollection<Book> allAvailable = new();

    private string searchText = "";
    private string searchLocation = "";
    private string selectedGenre = "Все жанры";

    private User currentUser;

    public User CurrentUser
    {
        get => currentUser;
        set => SetProperty(ref currentUser, value);
    }

    public ObservableCollection<Book> MyBooks { get; private set; } = new();

    public ObservableCollection<Book> AvailableBooks { get; private set; } = new();

    public ObservableCollection<Exchange_Request> IncomingRequests { get; private set; } = new();

    public ObservableCollection<HistoryRecord> History { get; private set; } = new();

    public ObservableCollection<Notification> Notifications { get; private set; } = new();

    public ObservableCollection<User> AllUsers { get; private set; } = new();

    public ObservableCollection<Review> Reviews { get; private set; } = new();

    public ObservableCollection<string> Genres { get; private set; } = new();

    public ObservableCollection<Book> BooksForModeration { get; private set; } = new();

    public bool IsAdmin => CurrentUser?.IdRole == 2;

    public string SearchText
    {
        get => searchText;
        set
        {
            if (SetProperty(ref searchText, value))
                FilterBooks();
        }
    }

    public string SearchLocation
    {
        get => searchLocation;
        set
        {
            if (SetProperty(ref searchLocation, value))
                FilterBooks();
        }
    }

    public string SelectedGenre
    {
        get => selectedGenre;
        set
        {
            if (SetProperty(ref selectedGenre, value))
                FilterBooks();
        }
    }

    public RelayCommand AddBookCommand { get; }
    public RelayCommand DeleteBookCommand { get; }
    public RelayCommand SaveProfileCommand { get; }
    public RelayCommand LogoutCommand { get; }
    public RelayCommand RequestExchangeCommand { get; }
    public RelayCommand AcceptRequestCommand { get; }
    public RelayCommand RejectRequestCommand { get; }
    public RelayCommand MarkNotificationReadCommand { get; }
    public RelayCommand LeaveReviewCommand { get; }
    public RelayCommand DeleteUserCommand { get; }
    public RelayCommand ApproveBookCommand { get; }
    public RelayCommand RejectBookCommand { get; }

    public MainViewModel(User user, IDialogService d)
    {
        currentUser = user;
        dialogs = d;

        AddBookCommand = new(_ =>
        {
            if (d.ShowAddBook(CurrentUser))
                LoadData();
        });

        DeleteBookCommand = new(DeleteBook);
        SaveProfileCommand = new(_ => SaveProfile());
        LogoutCommand = new(_ => d.ShowLogin());

        RequestExchangeCommand = new(RequestExchange);
        AcceptRequestCommand = new(AcceptRequest);
        RejectRequestCommand = new(RejectRequest);

        MarkNotificationReadCommand = new(MarkRead);
        LeaveReviewCommand = new(LeaveReview);
        DeleteUserCommand = new(DeleteUser);

        ApproveBookCommand = new(ApproveBook);
        RejectBookCommand = new(RejectBook);

        LoadData();
    }

    private void LoadDataInternal()
    {
        var c = AppDbContext.Instance;

        CurrentUser = c.Users.Find(CurrentUser.Id) ?? CurrentUser;

        LoadStatistics();

        MyBooks = new ObservableCollection<Book>(
            c.Books
                .Where(b => b.IdUser == CurrentUser.Id)
                .ToList()
        );

        allAvailable = new ObservableCollection<Book>(
            c.Books
                .Include(b => b.User)
                .Where(b =>
            b.IdUser != CurrentUser.Id &&
            b.ModerationStatus == "Одобрена")
                .ToList()
        );

        Genres = new ObservableCollection<string>(
            allAvailable
                .Select(b => b.Genre)
                .Where(g => !string.IsNullOrEmpty(g))
                .Distinct()
                .Prepend("Все жанры")
        );

        OnPropertyChanged(nameof(MyBooks));
        OnPropertyChanged(nameof(Genres));
        OnPropertyChanged(nameof(IsAdmin));

        if (IsAdmin)
        {
            BooksForModeration = new ObservableCollection<Book>(
                c.Books
                    .Include(b => b.User)
                    .Where(b => b.ModerationStatus == "На проверке")
                    .ToList()
            );
        }
        else
        {
            BooksForModeration.Clear();
        }

        OnPropertyChanged(nameof(BooksForModeration));

        FilterBooks();

        IncomingRequests = new ObservableCollection<Exchange_Request>(
            c.Exchange_Requests
                .Include(x => x.Book)
                .Include(x => x.Initiator)
                .Where(x =>
                    x.IdRecipient == CurrentUser.Id &&
                    x.Status == "Pending")
                .ToList()
        );

        OnPropertyChanged(nameof(IncomingRequests));

        Reviews = new ObservableCollection<Review>(
            c.Reviews
                .Include(r => r.Author)
                .Where(r => r.IdRecipient == CurrentUser.Id)
                .OrderByDescending(r => r.CreationDate)
                .ToList()
        );

        OnPropertyChanged(nameof(Reviews));

        History = new ObservableCollection<HistoryRecord>(
            c.HistoryRecords
                .Include(x => x.Book)
                .Include(x => x.Sender)
                .Include(x => x.Receiver)
                .Where(x =>
                    x.IdSender == CurrentUser.Id ||
                    x.IdReceiver == CurrentUser.Id)
                .ToList()
        );

        OnPropertyChanged(nameof(History));

        Notifications = new ObservableCollection<Notification>(
            c.Notifications
                .Where(x => x.IdUser == CurrentUser.Id)
                .ToList()
        );

        OnPropertyChanged(nameof(Notifications));

        if (CurrentUser.IdRole == 2)
        {
            AllUsers = new ObservableCollection<User>(
                c.Users.ToList()
            );

            OnPropertyChanged(nameof(AllUsers));
        }
    }

    private void LoadData()
    {
        try
        {
            LoadDataInternal();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage(
                "Не удалось выполнить операцию с базой данных.",
                "Ошибка базы данных");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Не удалось загрузить данные: " + ex.Message,
                "Ошибка");
        }
    }


    private void FilterBooks()
    {
        IEnumerable<Book> q = allAvailable;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            q = q.Where(b =>
                (b.Name ?? "").Contains(
                    SearchText,
                    StringComparison.OrdinalIgnoreCase) ||
                (b.Author ?? "").Contains(
                    SearchText,
                    StringComparison.OrdinalIgnoreCase)
            );
        }

        if (!string.IsNullOrWhiteSpace(SearchLocation))
        {
            q = q.Where(b =>
                (b.Location ?? "").Contains(
                    SearchLocation,
                    StringComparison.OrdinalIgnoreCase)
            );
        }

        if (!string.IsNullOrWhiteSpace(SelectedGenre) &&
            SelectedGenre != "Все жанры")
        {
            q = q.Where(b => b.Genre == SelectedGenre);
        }

        AvailableBooks = new ObservableCollection<Book>(q);

        OnPropertyChanged(nameof(AvailableBooks));
    }

    
private void DeleteBook(object? p)
{
    if (p is not Book b)
        return;

    try
    {
        var c = AppDbContext.Instance;
        var book = c.Books.Find(b.Id);

        if (book == null)
        {
            dialogs.ShowMessage("Книга не найдена!", "Ошибка");
            LoadData();
            return;
        }

        c.Books.Remove(book);
        c.SaveChanges();

        dialogs.ShowMessage("Книга удалена.");
        LoadData();
    }
    catch (DbUpdateException)
    {
        dialogs.ShowMessage(
            "Невозможно удалить книгу: она связана с запросами или историей обменов.",
            "Ошибка");
    }
    catch (Exception ex)
    {
        dialogs.ShowMessage(
            "Ошибка при удалении книги: " + ex.Message,
            "Ошибка");
    }
}



    private void SaveProfile()
    {
        string enteredName = CurrentUser.FullName?.Trim() ?? "";
        string enteredEmail = CurrentUser.Email?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(enteredName) ||
            string.IsNullOrWhiteSpace(enteredEmail))
        {
            dialogs.ShowMessage("Заполните ФИО и email!", "Ошибка");
            return;
        }

        if (enteredName.Length > 100 ||
            !System.Text.RegularExpressions.Regex.IsMatch(
                enteredName, @"^[\p{L}\s-]+$"))
        {
            dialogs.ShowMessage("Проверьте правильность ФИО!", "Ошибка");
            return;
        }

        try
        {
            var mail = new System.Net.Mail.MailAddress(enteredEmail);

            if (mail.Address != enteredEmail || enteredEmail.Length > 254)
            {
                dialogs.ShowMessage("Введите корректный email!", "Ошибка");
                return;
            }

            var c = AppDbContext.Instance;
            var u = c.Users.Find(CurrentUser.Id);

            if (u == null)
            {
                dialogs.ShowMessage("Пользователь не найден!", "Ошибка");
                return;
            }

            if (c.Users.Any(x =>
                x.Id != CurrentUser.Id && x.Email == enteredEmail))
            {
                dialogs.ShowMessage("Этот email уже используется!", "Ошибка");
                return;
            }

            u.FullName = enteredName;
            u.Email = enteredEmail;

            c.SaveChanges();

            CurrentUser.FullName = enteredName;
            CurrentUser.Email = enteredEmail;

            OnPropertyChanged(nameof(CurrentUser));

            dialogs.ShowMessage("Профиль сохранен!");
        }
        catch (FormatException)
        {
            dialogs.ShowMessage("Введите корректный email!", "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка при сохранении профиля: " + ex.Message, "Ошибка");
        }
    }


    private void RequestExchange(object? p)
    {
        if (p is not Book b)
            return;

        try
        {
            var c = AppDbContext.Instance;

            var book = c.Books.Find(b.Id);

            if (book == null)
            {
                dialogs.ShowMessage("Книга не найдена!", "Ошибка");
                LoadData();
                return;
            }

            if (book.IdUser == CurrentUser.Id)
            {
                dialogs.ShowMessage("Нельзя отправить запрос на собственную книгу!", "Ошибка");
                return;
            }

            if (book.ModerationStatus != "Одобрена")
            {
                dialogs.ShowMessage("Эта книга ещё не опубликована!", "Ошибка");
                return;
            }

            if (c.Exchange_Requests.Any(x =>
                x.IdBook == book.Id &&
                x.IdInitiator == CurrentUser.Id &&
                x.Status == "Pending"))
            {
                dialogs.ShowMessage("Вы уже отправили запрос на эту книгу!", "Ошибка");
                return;
            }

            var req = new Exchange_Request
            {
                IdBook = book.Id,
                IdInitiator = CurrentUser.Id,
                IdRecipient = book.IdUser,
                Message = "Хочу обменять эту книгу!",
                Status = "Pending",
                CreationDate = DateTime.Now
            };

            c.Exchange_Requests.Add(req);

            c.Notifications.Add(new Notification
            {
                IdUser = book.IdUser,
                Request = req,
                Text = $"Новый запрос на книгу '{book.Name}' от {CurrentUser.FullName}",
                Type = "Запрос",
                IsRead = false,
                CreationDate = DateTime.Now
            });

            c.SaveChanges();

            dialogs.ShowMessage("Запрос отправлен!");
            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка при отправке запроса: " + ex.Message, "Ошибка");
        }
    }


    private void AcceptRequest(object? p)
    {
        if (p is not Exchange_Request req)
            return;

        try
        {
            var c = AppDbContext.Instance;

            var request = c.Exchange_Requests
                .Include(x => x.Book)
                .FirstOrDefault(x => x.ID == req.ID);

            if (request == null || request.Status != "Pending")
            {
                dialogs.ShowMessage("Запрос уже обработан или не найден!", "Ошибка");
                LoadData();
                return;
            }

            var book = c.Books.Find(request.IdBook);

            if (book == null || book.IdUser != CurrentUser.Id)
            {
                dialogs.ShowMessage("Книга недоступна для обмена!", "Ошибка");
                LoadData();
                return;
            }

            request.Status = "Approved";
            request.CompletionDate = DateTime.Now;

            var h = new HistoryRecord
            {
                IdRequest = request.ID,
                IdBook = request.IdBook,
                IdSender = request.IdRecipient,
                IdReceiver = request.IdInitiator,
                CompletionDate = DateTime.Now
            };

            c.HistoryRecords.Add(h);

            book.IdUser = request.IdInitiator;

            c.Notifications.Add(new Notification
            {
                IdUser = request.IdInitiator,
                Request = request,
                Text = $"Ваш запрос на книгу '{book.Name}' одобрен!",
                Type = "Одобрено",
                IsRead = false,
                CreationDate = DateTime.Now
            });

            c.SaveChanges();

            dialogs.ShowMessage("Обмен подтвержден! Книга передана.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage("Не удалось сохранить обмен в базе данных.", "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка при подтверждении обмена: " + ex.Message, "Ошибка");
        }
    }


    private void RejectRequest(object? p)
    {
        if (p is not Exchange_Request req)
            return;

        try
        {
            var c = AppDbContext.Instance;

            var request = c.Exchange_Requests
                .FirstOrDefault(x => x.ID == req.ID);

            if (request == null || request.Status != "Pending")
            {
                dialogs.ShowMessage("Запрос уже обработан или не найден!", "Ошибка");
                LoadData();
                return;
            }

            if (request.IdRecipient != CurrentUser.Id)
            {
                dialogs.ShowMessage("У вас нет прав на обработку этого запроса!", "Ошибка");
                return;
            }

            request.Status = "Rejected";
            request.CompletionDate = null;

            c.Notifications.Add(new Notification
            {
                IdUser = request.IdInitiator,
                Request = request,
                Text = "Ваш запрос на книгу был отклонен.",
                Type = "Отклонено",
                IsRead = false,
                CreationDate = DateTime.Now
            });

            c.SaveChanges();

            dialogs.ShowMessage("Запрос отклонен.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage("Не удалось сохранить отказ в базе данных.", "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка при отклонении запроса: " + ex.Message, "Ошибка");
        }
    }


    private void MarkRead(object? p)
    {
        if (p is not Notification n)
            return;

        try
        {
            var c = AppDbContext.Instance;
            var notification = c.Notifications.Find(n.Id);

            if (notification == null)
            {
                dialogs.ShowMessage("Уведомление не найдено.", "Ошибка");
                LoadData();
                return;
            }

            if (notification.IdUser != CurrentUser.Id)
                return;

            notification.IsRead = true;
            c.SaveChanges();

            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка при прочтении уведомления: " + ex.Message,
                "Ошибка");
        }
    }

    private void LeaveReview(object? p)
    {
        if (p is not HistoryRecord h)
            return;

        var recipient = h.IdSender == CurrentUser.Id
            ? h.Receiver
            : h.Sender;

        if (recipient == null)
        {
            dialogs.ShowMessage(
                "Не удалось определить второго участника обмена.",
                "Ошибка");
            return;
        }

        var c = AppDbContext.Instance;

        if (c.Reviews.Any(x =>
            x.IdHistoryRecord == h.Id &&
            x.IdAuthor == CurrentUser.Id))
        {
            dialogs.ShowMessage(
                "Вы уже оставили отзыв по этому обмену.",
                "Отзыв уже существует");
            return;
        }

        if (dialogs.ShowAddReview(CurrentUser, recipient, h))
            LoadData();
    }

    private void DeleteUser(object? p)
    {
        if (p is not User u)
            return;

        if (u.Id == CurrentUser.Id)
        {
            dialogs.ShowMessage(
                "Вы не можете удалить самого себя!",
                "Ошибка");
            return;
        }

        if (!dialogs.Confirm(
            $"Вы уверены, что хотите удалить пользователя {u.FullName}?"))
            return;

        try
        {
            var c = AppDbContext.Instance;

            c.Books.RemoveRange(
                c.Books.Where(b => b.IdUser == u.Id)
            );

            c.Users.Remove(u);

            c.SaveChanges();

            dialogs.ShowMessage("Пользователь удален.");

            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка удаления: " + ex.Message,
                "Ошибка");
        }
    }

    private void LoadStatistics()
    {
        var c = AppDbContext.Instance;

        var records = c.HistoryRecords
            .Where(x =>
                x.IdSender == CurrentUser.Id ||
                x.IdReceiver == CurrentUser.Id)
            .ToList();

        TotalExchanges = records.Count;

        BooksReceived = records.Count(x =>
            x.IdReceiver == CurrentUser.Id);

        BooksGiven = records.Count(x =>
            x.IdSender == CurrentUser.Id);

        OnPropertyChanged(nameof(TotalExchanges));
        OnPropertyChanged(nameof(BooksReceived));
        OnPropertyChanged(nameof(BooksGiven));
    }

    private void ApproveBook(object? parameter)
    {
        if (parameter is not Book book || !IsAdmin)
            return;

        try
        {
            var c = AppDbContext.Instance;
            var dbBook = c.Books.Find(book.Id);

            if (dbBook == null || dbBook.ModerationStatus != "На проверке")
            {
                dialogs.ShowMessage("Книга уже обработана или не найдена.");
                LoadData();
                return;
            }

            dbBook.ModerationStatus = "Одобрена";
            c.SaveChanges();

            dialogs.ShowMessage("Книга одобрена и опубликована.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage("Не удалось сохранить решение модерации.", "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка модерации: " + ex.Message, "Ошибка");
        }
    }

    private void RejectBook(object? parameter)
    {
        if (parameter is not Book book || !IsAdmin)
            return;

        try
        {
            var c = AppDbContext.Instance;
            var dbBook = c.Books.Find(book.Id);

            if (dbBook == null || dbBook.ModerationStatus != "На проверке")
            {
                dialogs.ShowMessage("Книга уже обработана или не найдена.");
                LoadData();
                return;
            }

            dbBook.ModerationStatus = "Отклонена";
            c.SaveChanges();

            dialogs.ShowMessage("Книга отклонена.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage("Не удалось сохранить решение модерации.", "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка модерации: " + ex.Message, "Ошибка");
        }
    }

}