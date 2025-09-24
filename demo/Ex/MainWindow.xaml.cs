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
using Ex.Models;

namespace Ex
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {

            if (LoginTxb.Text != null && PasswTxb.Text != null)
            {
                try
                {
                    using (Exam1Context db = new Exam1Context())
                    {
                        User user = new User();

                        user = db.Users.FirstOrDefault(u => u.Login == LoginTxb.Text && u.Password == PasswTxb.Text);
                        if (user != null)
                        {
                            MessageBox.Show("добро пожаловать, " + user.Name + ' ' + user.Surname);
                            if (user.Role == 1)
                            {
                                AdminWindow adminWindow = new AdminWindow();
                                adminWindow.Show();
                                this.Close();
                            }
                            else
                            {
                                UserWindow userWindow = new UserWindow(user.Id);
                                userWindow.Show();
                                this.Close();
                            }
                        }
                        else MessageBox.Show("Пользователь не найден");
                    }
                }
                catch
                {
                    throw new Exception("к бд не делает");

                }
            }
            
        }

        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            RegWindow regWindow = new RegWindow();
            this.Close();
            regWindow.Show();   
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}