using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BookCrossing.Data;
using BookCrossing.Hash;
using BookCrossing.Interfaces;
using BookCrossing.Models;
using BookCrossing.Windows;

namespace BookCrossing
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window, ICrossingWindow
    { 
        private AppDbContext _context;
        public LoginWindow()
        {
            InitializeComponent();
            _context = AppDbContext.Instance;
            _context.Database.EnsureCreated();
            if (!_context.Roles.Any()) 
            {
                var newRole = new Role
                {
                    Name = "guest"

                };
                _context.Roles.Add(newRole);
                _context.SaveChanges();
            }
            
        }

        public void ToWindow()
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Close();
        }

        private void RegistrationButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ToWindow();
        }

        private void RegistrationButton_MouseEnter(object sender, MouseEventArgs e)
        {
            RegistrationButton.FontWeight = FontWeights.Bold;
        }

        private void RegistrationButton_MouseLeave(object sender, MouseEventArgs e)
        {
            RegistrationButton.FontWeight = FontWeights.Normal;
        }

        private void BtnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string passwordHash = PasswordHash.HashPassword(password);

                var user = _context.Users.FirstOrDefault(u => u.Login == login && u.Password == passwordHash);

                if (user != null)
                {
                    MessageBox.Show($"Добро пожаловать, {user.FullName}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindow mainWindow = new MainWindow(user);
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подключении к базе данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}