using System.Windows;
using Microsoftt_Entity_FrameWork.Models;
namespace Microsoftt_Entity_FrameWork.View.Authorization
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
                    Fio = FIOTextBox.Text,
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
