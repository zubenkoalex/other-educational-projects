using WpfApp1.DataContext;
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

namespace WpfApp1.Windows
{
    public partial class AddUserToShapeWindow : Window
    {
        public AddUserToShapeWindow()
        {
            InitializeComponent();
            using (ApplicationContext _context = new ApplicationContext())
            {
                ListViewUsers.ItemsSource = _context.Users;
            }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            if (ListViewUsers.SelectedItem != null)
            {
                this.DialogResult = true;
            }
            else
            {
                MessageBox.Show("Выберите пользователя");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
