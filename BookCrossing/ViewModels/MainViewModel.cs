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

    private void LoadData()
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

        var c = AppDbContext.Instance;

        c.Books.Remove(b);
        c.SaveChanges();

        LoadData();
    }

    private void SaveProfile()
    {
        var c = AppDbContext.Instance;

        var u = c.Users.Find(CurrentUser.Id);

        if (u != null)
        {
            u.FullName = CurrentUser.FullName;
            u.Email = CurrentUser.Email;

            c.SaveChanges();

            dialogs.ShowMessage("Профиль сохранен!");
        }
    }

    private void RequestExchange(object? p)
    {
        if (p is not Book b)
            return;

        var c = AppDbContext.Instance;

        var req = new Exchange_Request
        {
            IdBook = b.Id,
            IdInitiator = CurrentUser.Id,
            IdRecipient = b.IdUser,
            Message = "Хочу обменять эту книгу!",
            Status = "Pending",
            CreationDate = DateTime.Now
        };

        c.Exchange_Requests.Add(req);

        c.Notifications.Add(new Notification
        {
            IdUser = b.IdUser,
            Request = req,
            Text = $"Новый запрос на книгу '{b.Name}' от {CurrentUser.FullName}",
            Type = "Запрос",
            IsRead = false,
            CreationDate = DateTime.Now
        });

        c.SaveChanges();

        dialogs.ShowMessage("Запрос отправлен!");

        LoadData();
    }

    private void AcceptRequest(object? p)
    {
        if (p is not Exchange_Request req)
            return;

        var c = AppDbContext.Instance;

        req.Status = "Approved";
        req.CompletionDate = DateTime.Now;

        var h = new HistoryRecord
        {
            IdRequest = req.ID,
            IdBook = req.IdBook,
            IdSender = req.IdRecipient,
            IdReceiver = req.IdInitiator,
            CompletionDate = DateTime.Now
        };

        c.HistoryRecords.Add(h);

        var b = c.Books.Find(req.IdBook);

        if (b != null)
            b.IdUser = req.IdInitiator;

        c.Notifications.Add(new Notification
        {
            IdUser = req.IdInitiator,
            Request = req,
            Text = $"Ваш запрос на книгу '{b?.Name}' одобрен!",
            Type = "Одобрено",
            IsRead = false,
            CreationDate = DateTime.Now
        });

        c.SaveChanges();

        dialogs.ShowMessage("Обмен подтвержден! Книга передана.");

        LoadData();
    }

    private void RejectRequest(object? p)
    {
        if (p is not Exchange_Request req)
            return;

        var c = AppDbContext.Instance;

        req.Status = "Rejected";
        req.CompletionDate = null;

        c.Notifications.Add(new Notification
        {
            IdUser = req.IdInitiator,
            Request = req,
            Text = "Ваш запрос на книгу был отклонен.",
            Type = "Отклонено",
            IsRead = false,
            CreationDate = DateTime.Now
        });

        c.SaveChanges();

        dialogs.ShowMessage("Запрос отклонен.");

        LoadData();
    }

    private void MarkRead(object? p)
    {
        if (p is not Notification n)
            return;

        var c = AppDbContext.Instance;

        var x = c.Notifications.Find(n.Id);

        if (x != null)
        {
            x.IsRead = true;

            c.SaveChanges();

            LoadData();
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
        if (parameter is not Book book)
            return;

        if (!IsAdmin)
            return;

        var c = AppDbContext.Instance;
        var dbBook = c.Books.Find(book.Id);

        if (dbBook == null ||
            dbBook.ModerationStatus != "На проверке")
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

    private void RejectBook(object? parameter)
    {
        if (parameter is not Book book)
            return;

        if (!IsAdmin)
            return;

        var c = AppDbContext.Instance;
        var dbBook = c.Books.Find(book.Id);

        if (dbBook == null ||
            dbBook.ModerationStatus != "На проверке")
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
}