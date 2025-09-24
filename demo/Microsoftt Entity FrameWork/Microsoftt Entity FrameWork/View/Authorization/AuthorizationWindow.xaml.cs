using System.Windows;
using Microsoftt_Entity_FrameWork.Data;

namespace Microsoftt_Entity_FrameWork.View.Authorization
{
    public partial class AuthorizationWindow : Window
    {
        Kr2Context _context;
        public AuthorizationWindow()
        {
            InitializeComponent();
            _context = new Kr2Context();
        }

        private void Login_Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(LoginTextBox.Text) & !string.IsNullOrEmpty(PasswordTextBox.Text))
            {
                var user = _context.Users.FirstOrDefault(q => q.Login == LoginTextBox.Text & q.Password == PasswordTextBox.Text);
                if (user != null)
                {
                    MessageBox.Show("Авторизация прошла успешно");
                    DialogResult = true;
                    return;
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
        }

        private void Registration_Button_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationUser = new RegistrationWindow();

            registrationUser.ShowDialog();

            if (registrationUser.DialogResult == true)
            {
                var userFind = _context.Users.FirstOrDefault(q => q.Login == registrationUser.NewUser.Login);
                if (userFind == null)
                {
                    _context.Users.Add(registrationUser.NewUser);
                    _context.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Пользователь с таким логином уже существует");
                }

            }
        }
    }
}
