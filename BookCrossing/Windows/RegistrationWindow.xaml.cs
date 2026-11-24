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
using BookCrossing.Hash;
using BookCrossing.Interfaces;
using BookCrossing.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCrossing.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window, ICrossingWindow
    {
        private AppDbContext _context;
        public RegistrationWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();
        }

        public void ToWindow()
        {
            LoginWindow loginWinndow = new LoginWindow();
            loginWinndow.Show();
            this.Close();
        }

        private void EnterButton_MouseEnter(object sender, MouseEventArgs e)
        {
            EnterButton.FontWeight = FontWeights.Bold;
        }

        private void EnterButton_MouseLeave(object sender, MouseEventArgs e)
        {
            EnterButton.FontWeight = FontWeights.Normal;
        }

        private void EnterButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ToWindow();
        }

        private void BtnRegistr_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string confirm = txtConfirm.Password;
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirm) || string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool userExists = _context.Users.Any(u => u.Login == login);
            if (userExists)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newUser = new User
                {
                    Login = login,
                    Password = PasswordHash.HashPassword(password), 
                    FullName = fullName,               
                    Email = email,                    
                    IdRole = 1, 
                    RegistrationDate = DateTime.Now
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                ToWindow(); 
            }

            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении!" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


        }


    }
}
