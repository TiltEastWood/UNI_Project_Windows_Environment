using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using VINreader.Models;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class AddFuelViewModel : BaseViewModel
    {
        private readonly Car _selectedCar;
        private readonly IDialogService _dialogService;

        private string _kilometers;
        public string Kilometers
        {
            get => _kilometers;
            set
            {
                _kilometers = value;
                OnPropertyChanged();
            }
        }

        private string _liters;
        public string Liters
        {
            get => _liters;
            set
            {
                _liters = value;
                OnPropertyChanged();
            }
        }

        private string _cost;
        public string Cost
        {
            get => _cost;
            set
            {
                _cost = value;
                OnPropertyChanged();
            }
        }

        private DateTime? _fuelDate = DateTime.Today;
        public DateTime? FuelDate
        {
            get => _fuelDate;
            set
            {
                _fuelDate = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveFuelCommand { get; }
        public RelayCommand CancelCommand { get; }

        public event Action<bool> RequestClose;

        public AddFuelViewModel(Car selectedCar, IDialogService dialogService)
        {
            _selectedCar = selectedCar;
            _dialogService = dialogService;

            SaveFuelCommand = new RelayCommand(_ => SaveFuel());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void SaveFuel()
        {
            if (!double.TryParse(Kilometers, NumberStyles.Number, CultureInfo.CurrentCulture, out double kilometers) || !double.TryParse(Liters, NumberStyles.Number, CultureInfo.CurrentCulture, out double liters) || !double.TryParse(Cost, NumberStyles.Number, CultureInfo.CurrentCulture, out double cost))
            {
                _dialogService.ShowMessage("Ievadi derīgus skaitļus!");
                return;
            }

            if (kilometers <= 0 || liters <= 0 || cost < 0)
            {
                _dialogService.ShowMessage(
                    "Nobraukumam un litriem jābūt lielākiem par 0, bet cena nedrīkst būt negatīva!");
                return;
            }

            if (FuelDate == null)
            {
                _dialogService.ShowMessage("Izvēlies uzpildes datumu!");
                return;
            }

            if (FuelDate.Value.Date > DateTime.Today)
            {
                _dialogService.ShowMessage("Uzpildes datums nedrīkst būt nākotnē!");
                return;
            }

            FuelRecord record = new FuelRecord( FuelDate.Value, kilometers, liters, cost
            );

            _selectedCar.FuelHistory.Add(record);

            _dialogService.ShowMessage("Degvielas uzpilde veiksmīgi saglabāta!");

            RequestClose?.Invoke(true);
        }
    }
}
