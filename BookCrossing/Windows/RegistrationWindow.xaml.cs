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
using BookCrossing.Interfaces;

namespace BookCrossing.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window, ICrossingWindow
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        public void ToWindow()
        {
            LoginWindow loginWinndow = new LoginWindow();
            loginWinndow.Show();
            this.Close();
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            ToWindow();
        }
    }
}
