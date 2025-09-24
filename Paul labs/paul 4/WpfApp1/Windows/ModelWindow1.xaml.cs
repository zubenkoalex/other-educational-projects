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
using WpfApp1.Models;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для ModelWindow1.xaml
    /// </summary>
    public partial class ModelWindow1 : Window
    {
        public ModelWindow1()
        {
            InitializeComponent();

            
        }

        private void RegClick(object sender, RoutedEventArgs e)
        {
            ModelWindow2 model2 = new ModelWindow2();
            model2.ShowDialog();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            using (DbContext _context = new DbContext())
            {
                User aut = _context.Users.FirstOrDefault(q => q.Login == login.Text && q.Password == password.Text);
                if (aut != null)
                {
                    DialogResult = true;
                }
                else MessageBox.Show("Регистрация не пройдена");
            }
            
            
        }
    }
}
