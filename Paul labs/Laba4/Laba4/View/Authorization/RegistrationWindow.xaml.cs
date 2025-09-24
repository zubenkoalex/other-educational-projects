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
    public partial class RegistrationWindow : Window
    {
        private ApplicationContext _context = new ApplicationContext();
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailTextBox.Text;
            var password = PasswordBox.Password;

            if (_context.Users.Any(u => u.UserEmail == email))
            {
                MessageBox.Show("Пользователь с такой почтой уже существует");
                return;
            }

            var user = new User
            {
                UserEmail = email,
                Password = password,
                RoleName = "client"
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            MessageBox.Show("Регистрация клиента прошла успешно");
            DialogResult = true;
            return;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            return;
        }
    }
}
