using System.Windows;
using KR2.Data;
using KR2.Model;

namespace KR2.View
{
    public partial class AddUserToBid : Window
    {
        private ApplicationContext _context;
        public List<User> Users { get; set; }
        public User SelectUser { get; set; }
        public AddUserToBid(List<User> users)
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
