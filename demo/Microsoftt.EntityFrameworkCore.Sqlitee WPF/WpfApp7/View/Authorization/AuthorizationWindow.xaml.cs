using Microsoft.EntityFrameworkCore;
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
using WpfApp7.Data;
using WpfApp7.Model;

namespace WpfApp7.View.Authorization
{
    public partial class AuthorizationWindow : Window
    {
         ApplicationContext context;
        public AuthorizationWindow()
        {
            InitializeComponent();
            context = new ApplicationContext();
        }

        private void Enter_Button_Click(object sender, RoutedEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(LoginTextBox.Text) && !string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                User? CurrentUser = context.Users.FirstOrDefault(q => q.Login == LoginTextBox.Text && q.Password == PasswordTextBox.Text) ?? null;

                if (CurrentUser != null)
                {
                    if(CurrentUser.Role.Name == "Admin")
                    {
                        MessageBox.Show("Выполнен вход в качестве администратора");
                        AdminWindow adminWindow = new AdminWindow(CurrentUser, context);
                        this.Close();
                        adminWindow.Show();
                    }
                    else if (CurrentUser.Role.Name == "User")
                    {
                        MessageBox.Show("Выполнен вход в качестве пользователя");
                        UserWindow userWindow = new UserWindow(CurrentUser, context);
                        this.Close();
                        userWindow.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
        }

        private void Registration_Button_CLick(object sender, RoutedEventArgs e)
        {
            var registrationWindow = new RegistrationWindow();
            if (registrationWindow.ShowDialog() == true)
            {
                context.Users.Load();
            }
        }
    }

    
}
