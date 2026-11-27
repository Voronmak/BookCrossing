using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookCrossing.Data;
using BookCrossing.Infrastructure;
using BookCrossing.Models;
using BookCrossing.Windows;
using Microsoft.EntityFrameworkCore;

namespace BookCrossing
{
    public class MainViewModel : ViewModelBase
    {
        private User _currentUser;
        private ObservableCollection<Book> _myBooks;
        private ObservableCollection<Book> _availableBooks;
        private ObservableCollection<Exchange_Request> _incomingRequests;
        private ObservableCollection<HistoryRecord> _history;
        private ObservableCollection<Notification> _notifications;

        private string _searchText;
        private string _selectedGenre;
        private ObservableCollection<Book> _allAvailableBooks;

        public User CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Book> MyBooks
        {
            get => _myBooks;
            set { _myBooks = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Book> AvailableBooks
        {
            get => _availableBooks;
            set { _availableBooks = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Exchange_Request> IncomingRequests
        {
            get => _incomingRequests;
            set { _incomingRequests = value; OnPropertyChanged(); }
        }

        public ObservableCollection<HistoryRecord> History
        {
            get => _history;
            set { _history = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Notification> Notifications
        {
            get => _notifications;
            set { _notifications = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public ObservableCollection<string> Genres { get; set; }

        public string SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                _selectedGenre = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public ICommand AddBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand SaveProfileCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand RequestExchangeCommand { get; }
        public ICommand AcceptRequestCommand { get; }
        public ICommand RejectRequestCommand { get; }
        public ICommand MarkNotificationReadCommand { get; }
        public ICommand RefreshBooksCommand { get; } 

        public MainViewModel(User user)
        {
            CurrentUser = user;

            AddBookCommand = new RelayCommand(AddBook);
            DeleteBookCommand = new RelayCommand(DeleteBook);
            SaveProfileCommand = new RelayCommand(SaveProfile);
            LogoutCommand = new RelayCommand(Logout);
            RequestExchangeCommand = new RelayCommand(RequestExchange);
            AcceptRequestCommand = new RelayCommand(AcceptRequest);
            RejectRequestCommand = new RelayCommand(RejectRequest);
            MarkNotificationReadCommand = new RelayCommand(MarkNotificationRead);
            RefreshBooksCommand = new RelayCommand(o => LoadData());

            LoadData();
        }

        private void LoadData()
        {
            var context = AppDbContext.Instance;

            MyBooks = new ObservableCollection<Book>(context.Books.Where(b => b.IdUser == CurrentUser.Id).ToList());

            _allAvailableBooks = new ObservableCollection<Book>(context.Books.Where(b => b.IdUser != CurrentUser.Id).ToList());

            var genres = _allAvailableBooks.Select(b => b.Genre).Where(g => !string.IsNullOrEmpty(g)).Distinct().ToList();
            genres.Insert(0, "Все жанры");
            Genres = new ObservableCollection<string>(genres);
            SelectedGenre = "Все жанры";

            FilterBooks();

            IncomingRequests = new ObservableCollection<Exchange_Request>(
                context.Exchange_Requests
                .Include(r => r.Book)
                .Include(r => r.Initiator)
                .Where(r => r.IdRecipient == CurrentUser.Id && r.Status == "Pending")
                .ToList());

            History = new ObservableCollection<HistoryRecord>(
                context.HistoryRecords
                .Include(h => h.Book)
                .Include(h => h.Sender)
                .Include(h => h.Receiver)
                .Where(h => h.IdSender == CurrentUser.Id || h.IdReceiver == CurrentUser.Id)
                .ToList());

            Notifications = new ObservableCollection<Notification>(
                context.Notifications
                .Where(n => n.IdUser == CurrentUser.Id)
                .ToList());
        }

        private void FilterBooks()
        {
            if (_allAvailableBooks == null) return;

            var filtered = _allAvailableBooks.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(b =>
                    b.Name.ToLower().Contains(SearchText.ToLower()) ||
                    b.Author.ToLower().Contains(SearchText.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(SelectedGenre) && SelectedGenre != "Все жанры")
            {
                filtered = filtered.Where(b => b.Genre == SelectedGenre);
            }

            AvailableBooks = new ObservableCollection<Book>(filtered);
        }

        private void AddBook(object obj)
        {
            var addWindow = new AddBookWindow(CurrentUser);
            addWindow.Owner = Application.Current.MainWindow;

            if (addWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void DeleteBook(object obj)
        {
            if (obj is Book book)
            {
                var context = AppDbContext.Instance;
                context.Books.Remove(book);
                context.SaveChanges();
                MyBooks.Remove(book);
                LoadData();
            }
        }

        private void SaveProfile(object obj)
        {
            var context = AppDbContext.Instance;
            var userToUpdate = context.Users.Find(CurrentUser.Id);
            if (userToUpdate != null)
            {
                userToUpdate.FullName = CurrentUser.FullName;
                userToUpdate.Email = CurrentUser.Email;
                context.SaveChanges();
                MessageBox.Show("Профиль сохранен!");
            }
        }

        private void Logout(object obj)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Application.Current.Windows[0]?.Close();
        }

        private void RequestExchange(object obj)
        {
            if (obj is Book book)
            {
                var context = AppDbContext.Instance;
                var request = new Exchange_Request
                {
                    IdBook = book.Id,
                    IdInitiator = CurrentUser.Id,
                    IdRecipient = book.IdUser,
                    Message = "Хочу обменять эту книгу!",
                    Status = "Pending",
                    CreationDate = DateTime.Now
                };
                context.Exchange_Requests.Add(request);

                var notif = new Notification
                {
                    IdUser = book.IdUser,
                    Text = $"Новый запрос на книгу '{book.Name}' от {CurrentUser.FullName}",
                    Type = "Request",
                    IsRead = false,
                    CreationDate = DateTime.Now
                };
                context.Notifications.Add(notif);
                context.SaveChanges();

                MessageBox.Show("Запрос отправлен!");
                LoadData();
            }
        }

        private void AcceptRequest(object obj)
        {
            if (obj is Exchange_Request request)
            {
                var context = AppDbContext.Instance;
                request.Status = "Approved";
                request.CompletionDate = DateTime.Now;

                var history = new HistoryRecord
                {
                    IdRequest = request.ID,
                    IdBook = request.IdBook,
                    IdSender = request.IdRecipient,
                    IdReceiver = request.IdInitiator,
                    CompletionDate = DateTime.Now
                };
                context.HistoryRecords.Add(history);

                var book = context.Books.Find(request.IdBook);
                if (book != null) book.IdUser = request.IdInitiator;

                var notif = new Notification
                {
                    IdUser = request.IdInitiator,
                    Text = $"Ваш запрос на книгу '{book?.Name}' одобрен!",
                    Type = "Approved",
                    IsRead = false,
                    CreationDate = DateTime.Now
                };
                context.Notifications.Add(notif);

                context.SaveChanges();
                MessageBox.Show("Обмен подтвержден! Книга передана.");
                LoadData();
            }
        }

        private void RejectRequest(object obj)
        {
            if (obj is Exchange_Request request)
            {
                var context = AppDbContext.Instance;
                request.Status = "Rejected";
                request.CompletionDate = DateTime.Now;

                var notif = new Notification
                {
                    IdUser = request.IdInitiator,
                    Text = $"Ваш запрос на книгу был отклонен.",
                    Type = "Rejected",
                    IsRead = false,
                    CreationDate = DateTime.Now
                };
                context.Notifications.Add(notif);

                context.SaveChanges();
                MessageBox.Show("Запрос отклонен.");
                LoadData();
            }
        }

        private void MarkNotificationRead(object obj)
        {
            if (obj is Notification notif)
            {
                var context = AppDbContext.Instance;
                var dbNotif = context.Notifications.Find(notif.Id);
                if (dbNotif != null)
                {
                    dbNotif.IsRead = true;
                    context.SaveChanges();
                    LoadData();
                }
            }
        }
    }
}
