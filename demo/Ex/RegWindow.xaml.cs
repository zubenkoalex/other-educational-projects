using Ex.Models;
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
using Ex.Models;

namespace Ex
{
    /// <summary>
    /// Логика взаимодействия для RegWindow.xaml
    /// </summary>
    public partial class RegWindow : Window
    {
        public RegWindow()
        {
            InitializeComponent();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (LoginTxb.Text != "" && PasswTxb.Text != "" && NameTxb.Text != "" && SurnameTxb.Text != "" && PhoneTxb.Text != "")
            {
                User user = new User(); 
                user.Name = NameTxb.Text;
                user.Phone = PhoneTxb.Text; 
                user.Login = LoginTxb.Text;
                user.Surname = SurnameTxb.Text;
                user.Password = PasswTxb.Text;
                user.Role = 2;
                user.RegDate = DateOnly.FromDateTime(DateTime.Now);
                try
                {
                    using (Exam1Context db = new Exam1Context() )
                    {
                        user.RoleNavigation = db.Roles.Find(2);
                        db.Users.Add(user);
                        db.SaveChanges();
                        MessageBox.Show("аккаунт создан");
                    }

                }
                catch
                {
                    throw new Exception("не прёт");
                }
            }
            else
            {
                MessageBox.Show("Заполните все данные");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();   
            this.Close();
            mainWindow.Show();

        }
    }
}
