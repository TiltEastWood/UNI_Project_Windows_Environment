using System;
using VINreader.Models;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class EditServiceViewModel : BaseViewModel
    {
        private readonly ServiceRegistration _selectedService;
        private readonly IDialogService _dialogService;
        private string _city;
        private string _service;
        private string _repair;
        private DateTime? _startDate;
        private DateTime? _finishDate;

        public string City
        {
            get => _city;
            set
            {
                _city = value;
                OnPropertyChanged();
            }
        }

        public string Service
        {
            get => _service;
            set
            {
                _service = value;
                OnPropertyChanged();
            }
        }

        public string Repair
        {
            get => _repair;
            set
            {
                _repair = value;
                OnPropertyChanged();
            }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        public DateTime? FinishDate
        {
            get => _finishDate;
            set
            {
                _finishDate = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveCommand { get; }

        public event Action<bool> RequestClose;

        public EditServiceViewModel(ServiceRegistration service, IDialogService dialogService)
        {
            _selectedService = service;
            _dialogService = dialogService;
            City = service.city;
            Service = service.service;
            Repair = service.repair;
            StartDate = service.startDate;
            FinishDate = service.finishDate;
            SaveCommand = new RelayCommand(Save);
        }
        private void Save(object parameter)
        {
            if (string.IsNullOrWhiteSpace(City) ||
                string.IsNullOrWhiteSpace(Service) ||
                string.IsNullOrWhiteSpace(Repair) ||
                StartDate == null ||
                FinishDate == null)
            {
                _dialogService.ShowMessage("Lūdzu aizpildi visus laukus!");
                return;
            }

            if (FinishDate.Value < StartDate.Value)
            {
                _dialogService.ShowMessage("Beigu datums nevar būt agrāks par sākuma datumu");
                return;
            }

            _selectedService.city = City;
            _selectedService.service = Service;
            _selectedService.repair = Repair;
            _selectedService.startDate = StartDate.Value;
            _selectedService.finishDate = FinishDate.Value;

            _dialogService.ShowMessage("Servisa ieraksts veiksmīgi atjaunots");

            RequestClose?.Invoke(true);
        }
    }
}
