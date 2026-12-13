using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Input;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private string _name;
        private string _username;
        private string _password;
        private string _confirmPassword;

        private readonly IDialogService _dialogService;

        public event Action RequestClose;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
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
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            _dialogService = new DialogService();
            RegisterCommand = new RelayCommand(Register);
        }

        private void Register(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                _dialogService.ShowMessage("Ievadi lietotājvārdu!");
                return;
            }

            if (!Regex.IsMatch(Name ?? "", @"^[a-zA-ZĀ-Ž]{2,}$"))
            {
                _dialogService.ShowMessage("Vārdā jābūt vismaz diviem burtiem!");
                return;
            }

            if (!Regex.IsMatch(Password ?? "", @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
            {
                _dialogService.ShowMessage("Parolei jābūt vismaz 8 simboliem, ar lielo burtu, mazo burtu un ciparu!");
                return;
            }

            if (Password != ConfirmPassword)
            {
                _dialogService.ShowMessage("Paroles nesakrīt!");
                return;
            }

            UserServices.AddUser(Username, Password, Name);

            _dialogService.ShowMessage("Esi reģistrējies!");

            RequestClose?.Invoke();
        }
    }
}
