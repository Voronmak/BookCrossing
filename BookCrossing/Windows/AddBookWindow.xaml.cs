using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookCrossing.Data;
using BookCrossing.Models;

namespace BookCrossing.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddBookWindow.xaml
    /// </summary>
    public partial class AddBookWindow : Window
    {
        private User _currentUser;

        public AddBookWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Заполните хотя бы название и автора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = AppDbContext.Instance;
                var newBook = new Book
                {
                    Name = txtName.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    Genre = txtGenre.Text.Trim(),
                    ShortDescription = txtDescription.Text.Trim(),
                    DateAdded = DateTime.Now,
                    IdUser = _currentUser.Id,
                    Status = "Available"
                };

                if (DateTime.TryParse(txtYear.Text, out DateTime year))
                {
                    newBook.PublicationYear = year;
                }

                context.Books.Add(newBook);
                context.SaveChanges();

                MessageBox.Show("Книга успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
