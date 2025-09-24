using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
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
using WpfApp7.Data;
using WpfApp7.Model;

namespace WpfApp7.View.Authorization
{
    public partial class RegistrationWindow : Window
    {
        private ApplicationContext context;
        public User NewUser;
        public RegistrationWindow()
        {
            InitializeComponent();
            context = new ApplicationContext();
        }

        private void Registration_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(LoginTextBox.Text) && !string.IsNullOrWhiteSpace(PasswordTextBox.Text) &&
                !string.IsNullOrWhiteSpace(FIOTextBox.Text) && !string.IsNullOrWhiteSpace(PhoneNumberTextBox.Text))
            {

                if (context.Users.Any(u => u.Login == LoginTextBox.Text))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует");
                    return;
                }

                NewUser = new User()
                {
                    Login = LoginTextBox.Text,
                    Password = PasswordTextBox.Text,
                    RegistrationDate = DateOnly.FromDateTime(DateTime.Now),
                    FIO = FIOTextBox.Text,
                    PhoneNumber = PhoneNumberTextBox.Text,
                    Role = context.Roles.FirstOrDefault(q => q.Id == 2) 
                };

                context.Users.Add(NewUser);
                context.SaveChanges(); 

                MessageBox.Show("Регистрация прошла успешно");
                DialogResult = true; 
                Close();
            }
        }

        private void Cancel_Button_CLick(object sender, RoutedEventArgs e)
        {
            this.Close();
            return;
        }
    }
}
