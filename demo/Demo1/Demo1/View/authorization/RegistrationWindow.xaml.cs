using Demo1.Models;
using System.Windows;
using Demo1.Data;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Demo1.View.authorization
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        private Demo1Context _context;
        public User NewUser;
        public RegistrationWindow()
        {
            InitializeComponent();
            _context = new Demo1Context();
        }

        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Logreg.Text) && (!string.IsNullOrWhiteSpace(pasreg.Text)) && !string.IsNullOrWhiteSpace(namereg.Text) && (!string.IsNullOrWhiteSpace(surreg.Text)) && (!string.IsNullOrWhiteSpace(phonereg.Text)))
            {

                if (_context.Users.Any(q => q.Login == Logreg.Text))
                {
                    MessageBox.Show("Такой хуесос уже есть");
                    return;
                }
                NewUser = new User()
                {
                    Login = Logreg.Text,
                    Password = pasreg.Text,
                    Name = namereg.Text,
                    Surname = surreg.Text,
                    Phone = phonereg.Text,
                    Roles = _context.Roles.FirstOrDefault(q => q.Id == 2),
                    RegistrationDate = DateOnly.FromDateTime(DateTime.Now)
                };
                _context.Users.Add(NewUser);
                _context.SaveChanges();
                MessageBox.Show("Ты зарегался чмо ебанное");
                DialogResult = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            return;
        }
    }
}
