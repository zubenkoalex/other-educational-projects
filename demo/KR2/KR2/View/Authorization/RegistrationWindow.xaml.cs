using System.Windows;
using KR2.Model;
namespace KR2.View.Authorization
{
    public partial class RegistrationWindow : Window
    {
        public User NewUser;
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void Registration_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(LoginTextBox.Text) & !string.IsNullOrEmpty(PasswordTextBox.Text))
            {
                NewUser = new User()
                {
                    Login = LoginTextBox.Text,
                    Password = PasswordTextBox.Text,
                    RegistrarionDate = DateOnly.FromDateTime(DateTime.Now),
                    FIO = FIOTextBox.Text,
                    PhoneNumber = PhoneNumberTextBox.Text
                };
                MessageBox.Show("Регистрация прошла успешно");
                DialogResult = true;
                return;
            }
        }
        private void Close_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            return;
        }
    }
}
