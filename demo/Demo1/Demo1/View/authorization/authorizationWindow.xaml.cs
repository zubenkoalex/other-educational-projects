using System.Configuration;
using System.Windows;
using Demo1.Data;
using Demo1.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo1.View.authorization
{
    /// <summary>
    /// Логика взаимодействия для authorizationWindow.xaml
    /// </summary>
    public partial class authorizationWindow : Window
    {
        private Demo1Context _context;
        public authorizationWindow()
        {
            InitializeComponent();
            _context = new Demo1Context();
        }

        private void Log_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Login_Box.Text) && (!string.IsNullOrWhiteSpace(PassBox.Password.ToString())))
            {
                User? CurUser = _context.Users.FirstOrDefault(q => q.Login == Login_Box.Text && q.Password == PassBox.Password.ToString()) ?? null;
                if (CurUser != null)
                {
                    if (CurUser.RolesId == 1)
                    {
                        MessageBox.Show("Вход выполнен за админа");
                        AdminWindow adminWindow = new AdminWindow();
                        this.Close();
                        adminWindow.Show();

                    }
                    if (CurUser.RolesId == 2)
                    {
                        MessageBox.Show("Вход выполнен за хуесоса");
                        UserWindow userWindow = new UserWindow();
                        this.Close();
                        userWindow.Show();
                    }
                }
            }
            else
                MessageBox.Show("ди нахуй дура");
                    
            
        }

        private void Reg_Click_1(object sender, RoutedEventArgs e)
        {

            RegistrationWindow registrationWindow = new RegistrationWindow();
            if (registrationWindow.ShowDialog() == true)
            {
                _context.Users.Load();
            }
            
        }
    }
}
