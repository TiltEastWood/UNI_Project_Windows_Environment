using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Input;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class AddCarViewModel : BaseViewModel
    {
        private string _brand;
        private string _model;
        private string _registrationNumber;
        private string _vin;
        private string _technicalInspection;

        private readonly IDialogService _dialogService;
        public event Action RequestClose;

        public string Brand
        {
            get => _brand;
            set
            {
                _brand = value;
                OnPropertyChanged();
            }
        }

        public string Model
        {
            get => _model;
            set
            {
                _model = value;
                OnPropertyChanged();
            }
        }

        public string RegistrationNumber
        {
            get => _registrationNumber;
            set
            {
                _registrationNumber = value;
                OnPropertyChanged();
            }
        }

        public string VIN
        {
            get => _vin;
            set
            {
                _vin = value;
                OnPropertyChanged();
            }
        }

        public string TechnicalInspection
        {
            get => _technicalInspection;
            set
            {
                _technicalInspection = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCarCommand { get; }
        public ICommand CancelCommand { get; }

        public AddCarViewModel()
        {
            _dialogService = new DialogService();
            AddCarCommand = new RelayCommand(AddCar);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void AddCar(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Brand) || string.IsNullOrWhiteSpace(Model) || string.IsNullOrWhiteSpace(VIN))
            {
                _dialogService.ShowMessage("Aizpildi nepieciešamos laukus (Marka, Modelis, VIN)");
                return;
            }

            if (!Regex.IsMatch(VIN, @"^[A-HJ-NPR-Z0-9]{17}$"))
            {
                _dialogService.ShowMessage("Nederīgs VIN numurs! VIN jābūt tieši 17 simboliem.");
                return;
            }

            CarServices.AddCar(UserServices.CurrentUser, VIN, Brand, Model, RegistrationNumber, TechnicalInspection);
            _dialogService.ShowMessage("Auto ir pievienots tavam sarakstam");
            RequestClose?.Invoke();
        }

        private void Cancel(object parameter)
        {
            RequestClose?.Invoke();
        }
    }
}
