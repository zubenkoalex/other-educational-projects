using System.Windows.Input;
using System.ComponentModel;
using Fit.Model;
using System.Windows;
using System;
using Microsoft.EntityFrameworkCore;

namespace Fit.ViewModel
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;



        public event PropertyChangedEventHandler PropertyChanged;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public ICommand LoginCommand => new RelayCommand(Login);

        private async void Login()
        {
            using var context = new FitContext();

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == Username);
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден!");
                return;
            }

            if (!PasswordHasher.VerifyPassword(Password, user.PasswordHash, user.PasswordSalt))
            {
                MessageBox.Show("Неверный пароль!");
                return;
            }

            // Перейти к главному окну с учетом роли пользователя
            MessageBox.Show($"Авторизация успешна! Роль: {user.Role}");

        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
