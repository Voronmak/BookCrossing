using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BookCrossing.Infrastructure;
using BookCrossing.Services;
using BookCrossing.Models;

namespace BookCrossing.ViewModels;

/// <summary>
/// Состояние главного окна и команды управления библиотекой и обменами
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    public int TotalExchanges { get; private set; }

    public int BooksReceived { get; private set; }

    public int BooksGiven { get; private set; }

    private readonly IDialogService dialogs;

    private readonly IBookService bookService;

    private readonly IUserService userService;

    private readonly IExchangeService exchangeService;

    private readonly IHistoryService historyService;

    private readonly INotificationService notificationService;

    private readonly IReviewService reviewService;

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
    public RelayCommand ShowAboutCommand { get; }

    /// <summary>
    /// Выполняет операцию MainViewModel, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public MainViewModel(User user, IDialogService d, IBookService bookService, IUserService userService, IExchangeService exchangeService, IHistoryService historyService, INotificationService notificationService, IReviewService reviewService)
    {
        CurrentUser = user;
        dialogs = d;
        this.bookService = bookService;
        this.userService = userService;
        this.exchangeService = exchangeService;
        this.historyService = historyService;
        this.notificationService = notificationService;
        this.reviewService = reviewService;

        ShowAboutCommand = new RelayCommand(
            _ => dialogs.ShowAbout());

        AddBookCommand = new RelayCommand(_ => AddBook());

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

    /// <summary>
    /// Загружает операцию LoadDataInternal, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void LoadDataInternal()
    {
        CurrentUser = userService.GetById(CurrentUser.Id) ?? CurrentUser;

        LoadStatistics();

        MyBooks = new ObservableCollection<Book>(
            bookService.GetMyBooks(CurrentUser.Id)
        );

        allAvailable = new ObservableCollection<Book>(
            bookService.GetAvailableBooks(CurrentUser.Id)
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
                bookService.GetBooksForModeration()
            );
        }

        else

        {
            BooksForModeration.Clear();
        }

        OnPropertyChanged(nameof(BooksForModeration));

        FilterBooks();

        IncomingRequests = new ObservableCollection<Exchange_Request>(
            exchangeService.GetIncomingRequests(CurrentUser.Id));

        OnPropertyChanged(nameof(IncomingRequests));

        OnPropertyChanged(nameof(IncomingRequests));

        Reviews = new ObservableCollection<Review>(
            reviewService.GetReviews(CurrentUser.Id));

        OnPropertyChanged(nameof(Reviews));

        OnPropertyChanged(nameof(Reviews));

        History = new ObservableCollection<HistoryRecord>(
            historyService.GetHistory(CurrentUser.Id)
        );

        OnPropertyChanged(nameof(History));

        OnPropertyChanged(nameof(History));

        Notifications = new ObservableCollection<Notification>(
            notificationService.GetNotifications(CurrentUser.Id)
        );

        OnPropertyChanged(nameof(Notifications));

        OnPropertyChanged(nameof(Notifications));

        if (IsAdmin)
        {
            AllUsers = new ObservableCollection<User>(
                userService.GetAllUsers()
            );

            OnPropertyChanged(nameof(AllUsers));
        }
        else
        {
            AllUsers.Clear();
            OnPropertyChanged(nameof(AllUsers));
        }
    }

    /// <summary>
    /// Загружает операцию LoadData, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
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


    /// <summary>
    /// Фильтрует операцию FilterBooks, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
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

    /// <summary>
    /// Открывает окно добавления книги и обновляет данные после сохранения
    /// </summary>
    private void AddBook()
    {
        try
        {
            bool result = dialogs.ShowAddBook(CurrentUser);

            if (result)
            {
                LoadData();
            }
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Не удалось открыть окно добавления книги: " + ex.Message,
                "Ошибка");
        }
    }

    /// <summary>
    /// Удаляет операцию DeleteBook,
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void DeleteBook(object? p)
    {
        if (p is not Book b)
            return;

        try
        {
            if (!bookService.DeleteBook(b.Id))
            {
                dialogs.ShowMessage("Книга не найдена.", "Ошибка");
                LoadData();
                return;
            }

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
            dialogs.ShowMessage("Ошибка удаления: " + ex.Message, "Ошибка");
        }
    }

    /// <summary>
    /// Сохраняет операцию SaveProfile, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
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

            if (userService.EmailExists(enteredEmail, CurrentUser.Id))
            {
                dialogs.ShowMessage("Этот email уже используется!", "Ошибка");
                return;
            }

            CurrentUser.FullName = enteredName;
            CurrentUser.Email = enteredEmail;

            if (!userService.UpdateProfile(CurrentUser))
            {
                dialogs.ShowMessage("Пользователь не найден!", "Ошибка");
                return;
            }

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

    /// <summary>
    /// Создаёт запрос операцию RequestExchange, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void RequestExchange(object? p)
    {
        if (p is not Book book)
            return;

        try
        {
            bool result = exchangeService.CreateRequest(
                book.Id,
                CurrentUser.Id,
                CurrentUser.FullName);

            if (!result)
            {
                dialogs.ShowMessage(
                    "Не удалось отправить запрос. Проверьте доступность книги.",
                    "Ошибка");
                LoadData();
                return;
            }

            dialogs.ShowMessage("Запрос отправлен!");
            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка при отправке запроса: " + ex.Message,
                "Ошибка");
        }
    }

    /// <summary>
    /// Принимает операцию AcceptRequest, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void AcceptRequest(object? p)
    {
        if (p is not Exchange_Request request)
            return;

        try
        {
            if (!exchangeService.AcceptRequest(request.ID, CurrentUser.Id))
            {
                dialogs.ShowMessage(
                    "Запрос уже обработан, не найден или недоступен.",
                    "Ошибка");
                LoadData();
                return;
            }

            dialogs.ShowMessage("Обмен подтвержден! Книга передана.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage(
                "Не удалось сохранить обмен в базе данных.",
                "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка при подтверждении обмена: " + ex.Message,
                "Ошибка");
        }
    }

    /// <summary>
    /// Отклоняет операцию RejectRequest, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void RejectRequest(object? p)
    {
        if (p is not Exchange_Request request)
            return;

        try
        {
            if (!exchangeService.RejectRequest(request.ID, CurrentUser.Id))
            {
                dialogs.ShowMessage(
                    "Запрос уже обработан, не найден или у вас нет прав.",
                    "Ошибка");
                LoadData();
                return;
            }

            dialogs.ShowMessage("Запрос отклонен.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage(
                "Не удалось сохранить отказ в базе данных.",
                "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка при отклонении запроса: " + ex.Message,
                "Ошибка");
        }
    }

    /// <summary>
    /// Отмечает операцию MarkRead, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void MarkRead(object? p)
    {
        if (p is not Notification notification)
            return;

        try
        {
            if (!notificationService.MarkAsRead(notification.Id, CurrentUser.Id))
            {
                dialogs.ShowMessage("Уведомление не найдено.", "Ошибка");
                LoadData();
                return;
            }

            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка при прочтении уведомления: " + ex.Message,
                "Ошибка");
        }
    }

    /// <summary>
    /// Добавляет операцию LeaveReview, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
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

        if (reviewService.HasReview(h.Id, CurrentUser.Id))
        {
            dialogs.ShowMessage(
                "Вы уже оставили отзыв по этому обмену.",
                "Отзыв уже существует");
            return;
        }

        if (dialogs.ShowAddReview(CurrentUser, recipient, h))
            LoadData();
    }

    /// <summary>
    /// Удаляет операцию DeleteUser,
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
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
            if (!userService.DeleteUser(u.Id))
            {
                dialogs.ShowMessage("Пользователь не найден.", "Ошибка");
                return;
            }

            dialogs.ShowMessage("Пользователь удален.");
            LoadData();
        }
        catch (DbUpdateException)
        {
            dialogs.ShowMessage(
                "Нельзя удалить пользователя: с ним связаны записи в системе.",
                "Ошибка");
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage(
                "Ошибка удаления: " + ex.Message,
                "Ошибка");
        }
    }

    /// <summary>
    /// Загружает операцию LoadStatistics, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void LoadStatistics()
    {
        var statistics = historyService.GetStatistics(CurrentUser.Id);

        TotalExchanges = statistics.Total;
        BooksReceived = statistics.Received;
        BooksGiven = statistics.Given;

        OnPropertyChanged(nameof(TotalExchanges));
        OnPropertyChanged(nameof(BooksReceived));
        OnPropertyChanged(nameof(BooksGiven));
    }

    /// <summary>
    /// Одобряет операцию ApproveBook, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void ApproveBook(object? parameter)
    {
        if (parameter is not Book book || !IsAdmin)
            return;

        try
        {
            if (!bookService.SetModerationStatus(book.Id, "Одобрена"))
            {
                dialogs.ShowMessage("Книга уже обработана или не найдена.");
                LoadData();
                return;
            }

            dialogs.ShowMessage("Книга одобрена и опубликована.");
            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка модерации: " + ex.Message, "Ошибка");
        }
    }

    /// <summary>
    /// Отклоняет операцию RejectBook, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void RejectBook(object? parameter)
    {
        if (parameter is not Book book || !IsAdmin)
            return;

        try
        {
            if (!bookService.SetModerationStatus(book.Id, "Отклонена"))
            {
                dialogs.ShowMessage("Книга уже обработана или не найдена.");
                LoadData();
                return;
            }

            dialogs.ShowMessage("Книга отклонена.");
            LoadData();
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка модерации: " + ex.Message, "Ошибка");
        }
    }
}
