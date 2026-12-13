using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using VINreader.Models;
using VINreader.Services;
using VINreader.Views;

namespace VINreader.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        private string _password;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(Login);
            RegisterCommand = new RelayCommand(Register);
        }
        private void Register(object parameter)
        {
            RegisterView registerView = new RegisterView();
            registerView.ShowDialog();
        }

        private void Login(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Aizpildi laukus lai ielogotos");
                return;
            }

            User user = UserServices.GetUser(Username);

            if (user == null || user.Password != Password)
            {
                MessageBox.Show("Nepareizs lietotājs vai parole");
                return;
            }
            try
            {
                UserServices.CurrentUser = user;

                MainWindow mainWindow = new MainWindow();


                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();


                LoginView loginWindow = null;

                foreach (Window window in Application.Current.Windows)
                {
                    if (window is LoginView)
                    {
                        loginWindow = (LoginView)window;
                        break;
                    }
                }

                loginWindow?.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Kļūda");
            }
        }
    }
}
