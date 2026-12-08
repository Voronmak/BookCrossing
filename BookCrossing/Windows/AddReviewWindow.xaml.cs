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
    /// Логика взаимодействия для AddReviewWindow.xaml
    /// </summary>
    
    public partial class AddReviewWindow : Window
    {
        private User _author;
        private User _recipient;

        public AddReviewWindow(User author, User recipient)
        {
            InitializeComponent();
            _author = author;
            _recipient = recipient;
            cmbRating.SelectedIndex = 0;
        }

        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            var context = AppDbContext.Instance;

            int rating = 5 - cmbRating.SelectedIndex;

            var review = new Review
            {
                IdAuthor = _author.Id,
                IdRecipient = _recipient.Id,
                Rating = rating,
                Comment = txtComment.Text.Trim(),
                CreationDate = DateTime.Now
            };

            context.Reviews.Add(review);
            context.SaveChanges();

            var allReviews = context.Reviews.Where(r => r.IdRecipient == _recipient.Id).ToList();
            if (allReviews.Any())
            {
                double newRating = allReviews.Average(r => r.Rating);

                var dbUser = context.Users.Find(_recipient.Id);
                if (dbUser != null)
                {
                    context.SaveChanges();
                }
            }

            MessageBox.Show("Отзыв успешно отправлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.DialogResult = true;
            this.Close();
        }
    }
}
