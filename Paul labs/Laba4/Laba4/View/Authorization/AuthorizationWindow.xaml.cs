using Laba4.Data;
using Laba4.Models;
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

namespace Laba4.View.Authorization
{
    public partial class AuthorizationWindow : Window
    {
        private ApplicationContext _context = new ApplicationContext();
        public AuthorizationWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailTextBox.Text;
            var password = PasswordBox.Password;

            var user = _context.Users.FirstOrDefault(u => u.UserEmail == email);

            if (user != null && user.Password == password)
            {
                if (user.RoleName == "admin") MessageBox.Show("Выполнен вход в качестве администратора");
                else if (user.RoleName == "mechanic") MessageBox.Show("Выполнен вход в качестве механика");
                else if (user.RoleName == "client") MessageBox.Show("Выполнен вход в качестве клиента");
                DialogResult = true;
                return;

            }

            else MessageBox.Show("Неверный email или пароль");
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();

            registrationWindow.ShowDialog();
        }

    }
}
