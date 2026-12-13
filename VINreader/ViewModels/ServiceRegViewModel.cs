using System;
using System.Collections.Generic;
using System.Text;
using VINreader.Models;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class ServiceRegViewModel : BaseViewModel
    {
        private readonly Car _selectedCar;
        private readonly IDialogService _dialogService;

        private string _city;
        private string _service;
        private string _repair;
        private DateTime? _selectedDate;
        private bool _temporaryCar;
        private bool _isTemporaryCarEnabled;
        private string _finishDateText = "Remonts tiks pabeigts: ";

        public string City
        {
            get => _city;
            set
            {
                _city = value;
                OnPropertyChanged();
                UpdateFinishDate();
            }
        }
        public string Service
        {
            get => _service;
            set
            {
                _service = value;
                OnPropertyChanged();
                UpdateFinishDate();
            }
        }
        public string Repair
        {
            get => _repair;
            set
            {
                _repair = value;
                OnPropertyChanged();
                UpdateFinishDate();
            }
        }
        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
                UpdateFinishDate();
            }
        }
        public bool TemporaryCar
        {
            get => _temporaryCar;
            set
            {
                _temporaryCar = value;
                OnPropertyChanged();
            }
        }
        public bool IsTemporaryCarEnabled
        {
            get => _isTemporaryCarEnabled;
            set
            {
                _isTemporaryCarEnabled = value;
                OnPropertyChanged();
            }
        }
        public string FinishDateText
        {
            get => _finishDateText;
            set
            {
                _finishDateText = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand ConfirmCommand { get; }

        public event Action<bool> RequestClose;

        public ServiceRegViewModel(Car selectedCar, IDialogService dialogService)
        {
            _selectedCar = selectedCar;
            _dialogService = dialogService;

            ConfirmCommand = new RelayCommand(ConfirmRegister);
        }

        private DateTime CalculateFinishDate()
        {
            DateTime finishDate = SelectedDate.Value.Date;

            if (Repair == "Bremžu maiņa")
                finishDate = finishDate.AddDays(0);
            else if (Repair == "Balstiekārtas remonts")
                finishDate = finishDate.AddDays(2);
            else if (Repair == "Motora remonts")
                finishDate = finishDate.AddDays(3);
            else if (Repair == "Virsbūves remonts")
                finishDate = finishDate.AddDays(4);

            return finishDate;
        }

        private void UpdateFinishDate()
        {
            FinishDateText = "Remonts tiks pabeigts: ";

            if (SelectedDate == null ||
                string.IsNullOrEmpty(Repair) ||
                string.IsNullOrEmpty(Service) ||
                string.IsNullOrEmpty(City))
            {
                IsTemporaryCarEnabled = false;
                TemporaryCar = false;
                return;
            }

            DateTime finishDate = CalculateFinishDate();

            int repairDays = (finishDate - SelectedDate.Value.Date).Days;

            IsTemporaryCarEnabled = repairDays > 2;

            if (!IsTemporaryCarEnabled)
                TemporaryCar = false;

            FinishDateText = "Remonts tiks pabeigts: " + finishDate.ToString("dd.MM.yyyy");
        }
        private void ConfirmRegister(object parameter)
        {
            if (string.IsNullOrEmpty(City) ||
                string.IsNullOrEmpty(Repair) ||
                string.IsNullOrEmpty(Service) ||
                SelectedDate == null)
            {
                _dialogService.ShowMessage("Lūdzu aizpildi visus laukus!");
                return;
            }

            if (SelectedDate.Value.Date < DateTime.Today ||
                SelectedDate.Value.DayOfWeek == DayOfWeek.Saturday ||
                SelectedDate.Value.DayOfWeek == DayOfWeek.Sunday)
            {
                _dialogService.ShowMessage("Izvēlies derīgu darba dienu!");
                return;
            }

            DateTime startDate = SelectedDate.Value.Date;
            DateTime endDate = CalculateFinishDate();

            ServiceRegistration registration =
                new ServiceRegistration(City, Service, Repair, startDate, endDate);

            registration.TemporaryCar = TemporaryCar;

            _selectedCar.Servicehistory.Add(registration);

            _dialogService.ShowMessage("Serviss veiksmīgi pieteikts un reģistrēts datu bāzē!");

            RequestClose?.Invoke(true);
        }
    }
}
