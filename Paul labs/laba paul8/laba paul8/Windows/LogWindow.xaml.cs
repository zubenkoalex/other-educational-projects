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
using laba_paul8.Data;
using laba_paul8.Model;

namespace laba_paul8.Windows
{
    
    public partial class LogWindow : Window
    {
        private ApplicationContext context;
        public LogWindow(ApplicationContext context)
        {
            InitializeComponent();
            this.context = context;
        }



        private void Button_Auth_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(BoxId.Text) &&
                !string.IsNullOrWhiteSpace(PasswordId.Text))
            {
                User? authUser = context.Users.FirstOrDefault(
                    q => q.EmployId == BoxId.Text &&
                    q.Password == PasswordId.Text);
                if (authUser != null)
                {
                    DialogResult = true;
                    return;
                }
                else
                    MessageBox.Show("Пользователь не найден");
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }

        private void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            RegWindow regWindow = new RegWindow(context);
            regWindow.ShowDialog();
        }

        private void Button_Exit_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            return;
        }
    }
}
