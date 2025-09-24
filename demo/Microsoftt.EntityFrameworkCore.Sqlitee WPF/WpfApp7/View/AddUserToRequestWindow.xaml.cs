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

namespace WpfApp7.View
{
    public partial class AddUserToRequestWindow : Window
    {
        private ApplicationContext context;
        public List<User> Users { get; set; }
        public User SelectUser { get; set; }
        public AddUserToRequestWindow(List<User> users)
        {
            InitializeComponent();
            DataContext = this;
            Users = users;
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            if (SelectUser != null)
            {
                MessageBox.Show("Пользователь успешно добавлен к заявке");
                DialogResult = true;
                return;
            }
            else
            {
                MessageBox.Show("Пользователь не выбран");
            }
        }

        private void Close_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
