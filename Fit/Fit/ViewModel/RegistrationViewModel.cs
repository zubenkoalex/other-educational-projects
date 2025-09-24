using System.Windows.Input;
using System.ComponentModel;
using Fit.Model.Entity;
using Fit.Model;
using System.Windows;
using System;
using Microsoft.EntityFrameworkCore;

namespace Fit.ViewModel
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;
        private string _confirmPassword;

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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged(nameof(ConfirmPassword));
            }
        }

        public ICommand RegisterCommand => new RelayCommand(Register);

        private async void Register()
        {
            if (Password != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            using var context = new FitContext();

            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Username == Username);
            if (existingUser != null)
            {
                MessageBox.Show("Пользователь уже существует!");
                return;
            }

            var (hash, salt) = PasswordHasher.HashPassword(Password);
            var newUser = new User
            {
                Username = Username,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "Client" // Установите роль по умолчанию или выберите из ComboBox
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();

            MessageBox.Show("Регистрация успешна!");
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
