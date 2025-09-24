using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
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
using WpfApp1.Models;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для ModelWindow2.xaml
    /// </summary>
    public partial class ModelWindow2 : Window
    {
        public ModelWindow2()
        {
            InitializeComponent();
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            User user1 = new User();

            user1.Name = Name.Text;
            user1.Surname = Surname.Text;
            user1.Lastname = Lastname.Text;
            user1.Login = login1.Text;
            user1.Password = pass.Text;

            using(DbContext _context = new DbContext())
            {
                _context.Users.Add(user1);
            }
            MessageBox.Show("Регистрация прошла успешно");

            DialogResult = true;
        }
    }
}
