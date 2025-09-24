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
using demo2.Data;
using demo2.Model;

namespace demo2.View.authorization
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            RegWindow regWindow = new RegWindow();
            regWindow.ShowDialog();
            
        }

        private void Log_Click(object sender, RoutedEventArgs e)
        {
            if (LogBox.Text != null && Pasbox.Text != null)
            {
                
                using (InvContext db = new InvContext())
                {
                    User user = new User();
                    user = db.Users.FirstOrDefault(u => u.Password == Pasbox.Text && u.Login ==LogBox.Text);
                    if (user != null)
                        if (user.RoleId == 1)
                        {
                            AdminWindow adminWindow = new AdminWindow();
                            this.Close();
                            adminWindow.Show();
                            MessageBox.Show("Вход выполнен под админом");
                        }
                    else
                        {
                            UserWindow userWindow = new UserWindow();
                            this.Close();
                            userWindow.Show();
                            MessageBox.Show("Вход выполнен под пользователем");
                        }
                }
            }
        }
    }
}
