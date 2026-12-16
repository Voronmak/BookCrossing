using BookCrossing.Infrastructure;
using BookCrossing.Services;
using BookCrossing.Models;
namespace BookCrossing.ViewModels;

/// <summary>
/// Управляет заполнением и сохранением формы добавления книги
/// </summary>
public sealed class AddBookViewModel : ViewModelBase
{
    private readonly User user;
    private readonly IDialogService dialogs;
    private readonly IBookService bookService;
    private string name = "", author = "", genre = "", year = "", location = "", description = "", cover = "", status = "Новая";
    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }
    public string Author
    {
        get => author;
        set => SetProperty(ref author, value);
    }
    public string Genre
    {
        get => genre;
        set => SetProperty(ref genre, value);
    }
    public string Year
    {
        get => year;
        set => SetProperty(ref year, value);
    }
    public string Location
    {
        get => location;
        set => SetProperty(ref location, value);
    }
    public string Description
    {
        get => description;
        set => SetProperty(ref description, value);
    }
    public string Cover
    {
        get => cover;
        set => SetProperty(ref cover, value);
    }
    public string Status
    {
        get => status;
        set => SetProperty(ref status, value);
    }
    public string[] Statuses { get; } = { "Новая", "Хорошая", "Потрепанная" };
    public RelayCommand SelectImageCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    /// <summary>
    /// Добавляет операцию AddBookViewModel, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    public AddBookViewModel(User user, IDialogService d, IBookService bookService)
    {
        this.user = user;
        this.bookService = bookService;
        dialogs = d;
        SelectImageCommand = new(_ => {
            var p = d.SelectImage();
            if (p != null)
                Cover = p;
        });
        SaveCommand = new(_ => Save());
        CancelCommand = new(_ => d.CloseCurrent());
    }

    /// <summary>
    /// Сохраняет операцию Save, 
    /// обеспечивая соответствующую функцию приложения
    /// </summary>
    private void Save()
    {
        string enteredName = Name?.Trim() ?? "";
        string enteredAuthor = Author?.Trim() ?? "";
        string enteredGenre = Genre?.Trim() ?? "";
        string enteredLocation = Location?.Trim() ?? "";
        string enteredDescription = Description?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(enteredName) ||
            string.IsNullOrWhiteSpace(enteredAuthor))
        {
            dialogs.ShowMessage("Введите название и автора книги!", "Ошибка");
            return;
        }

        if (enteredName.Length > 150 || enteredAuthor.Length > 100)
        {
            dialogs.ShowMessage(
                "Название книги — не более 150 символов, автор — не более 100.",
                "Ошибка");
            return;
        }

        if (enteredGenre.Length > 50)
        {
            dialogs.ShowMessage("Жанр не должен превышать 50 символов!", "Ошибка");
            return;
        }

        if (!int.TryParse(Year, out var y) ||
            y < 1000 || y > DateTime.Now.Year)
        {
            dialogs.ShowMessage("Введите корректный год издания!", "Ошибка");
            return;
        }

        if (string.IsNullOrWhiteSpace(enteredLocation))
        {
            dialogs.ShowMessage("Укажите местоположение книги!", "Ошибка");
            return;
        }

        if (enteredLocation.Length > 200)
        {
            dialogs.ShowMessage("Местоположение не должно превышать 200 символов!", "Ошибка");
            return;
        }

        if (enteredDescription.Length > 1000)
        {
            dialogs.ShowMessage("Описание не должно превышать 1000 символов!", "Ошибка");
            return;
        }

        if (!Statuses.Contains(Status))
        {
            dialogs.ShowMessage("Выберите корректное состояние книги!", "Ошибка");
            return;
        }

        try
        {
            var book = new Book
            {
                Name = enteredName,
                Author = enteredAuthor,
                Genre = enteredGenre,
                PublicationYear = new DateTime(y, 1, 1),
                Location = enteredLocation,
                ShortDescription = enteredDescription,
                DateAdded = DateTime.Now,
                IdUser = user.Id,
                Status = Status,
                ModerationStatus = "На проверке",
                Cover = Cover
            };

            bookService.AddBook(book);

            dialogs.ShowMessage("Книга успешно добавлена!", "Успех");

            System.Windows.Application.Current.Windows
                .OfType<System.Windows.Window>()
                .FirstOrDefault(w => w.IsActive)!.DialogResult = true;
        }
        catch (Exception ex)
        {
            dialogs.ShowMessage("Ошибка при сохранении: " + ex.Message, "Ошибка");
        }
    }
}