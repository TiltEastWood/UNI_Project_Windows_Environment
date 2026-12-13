using System;
using VINreader.Models;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class EditCarViewModel : BaseViewModel
    {
        private readonly Car _selectedCar;
        private readonly IDialogService _dialogService;

        private string _brand;
        private string _model;
        private string _vin;
        private string _registrationNumber;
        private string _technicalInspection;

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

        public string VIN
        {
            get => _vin;
            set
            {
                _vin = value;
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

        public string TechnicalInspection
        {
            get => _technicalInspection;
            set
            {
                _technicalInspection = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public event Action<bool> RequestClose;

        public EditCarViewModel(Car selectedCar, IDialogService dialogService)
        {
            _selectedCar = selectedCar;
            _dialogService = dialogService;

            Brand = selectedCar.Brand;
            Model = selectedCar.Model;
            VIN = selectedCar.VIN;
            RegistrationNumber = selectedCar.RegistrationNumber;
            TechnicalInspection = selectedCar.TehnicalInspection;

            SaveCommand = new RelayCommand(SaveCar);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void SaveCar(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Brand) ||
                string.IsNullOrWhiteSpace(Model) ||
                string.IsNullOrWhiteSpace(VIN))
            {
                _dialogService.ShowMessage("Aizpildi obligātos laukus!");
                return;
            }

            _selectedCar.Brand = Brand.Trim();
            _selectedCar.Model = Model.Trim();
            _selectedCar.VIN = VIN.Trim().ToUpper();
            _selectedCar.RegistrationNumber = RegistrationNumber;
            _selectedCar.TehnicalInspection = TechnicalInspection;

            _dialogService.ShowMessage("Automašīnas dati ir atjaunoti!");

            RequestClose?.Invoke(true);
        }

        private void Cancel(object parameter)
        {
            RequestClose?.Invoke(false);
        }
    }
}
