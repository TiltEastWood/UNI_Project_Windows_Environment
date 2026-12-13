using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using VINreader.Models;
using VINreader.Services;
using VINreader.Views;

namespace VINreader.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IDialogService _dialogService;
        private Car _selectedCar;
        private ServiceRegistration _selectedService;
        private string _searchVinText;
        private string _additionalInfoText;

        public string Name => UserServices.CurrentUser?.Name ?? "";

        public string AutoChosenText
        {
            get
            {
                if (_selectedCar == null)
                    return "Auto: ";

                return "Auto: " + _selectedCar.Brand + " " + _selectedCar.Model;
            }
        }

        public string SearchVinText
        {
            get => _searchVinText;
            set
            {
                _searchVinText = value;
                OnPropertyChanged();
            }
        }

        public string AdditionalInfoText
        {
            get => _additionalInfoText;
            set
            {
                _additionalInfoText = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ServiceRegistration> ServiceHistory
        { get; } = new ObservableCollection<ServiceRegistration>();

        public ServiceRegistration SelectedService
        {
            get => _selectedService;
            set
            {
                _selectedService = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCarCommand { get; }
        public ICommand YourCarCommand { get; }
        public ICommand ServiceRegCommand { get; }
        public ICommand SearchVinCommand { get; }
        public ICommand EditServiceCommand { get; }
        public ICommand DeleteServiceCommand { get; }
        public ICommand AddFuelCommand { get; }

        public MainViewModel()
        {
            _dialogService = new DialogService();
            AddCarCommand = new RelayCommand(AddCar);
            YourCarCommand = new RelayCommand(YourCar);
            ServiceRegCommand = new RelayCommand(ServiceReg);
            SearchVinCommand = new RelayCommand(async parameter => await SearchVinAsync());
            EditServiceCommand = new RelayCommand(EditService);
            DeleteServiceCommand = new RelayCommand(DeleteService);
            AddFuelCommand = new RelayCommand(AddFuel);
        }

        private void AddCar(object parameter)
        {
            _dialogService.ShowAddCar();
        }

        private void YourCar(object parameter)
        {
            Car selectedCar = _dialogService.ShowYourCars();

            if (selectedCar != null)
            {
                _selectedCar = selectedCar;

                OnPropertyChanged(nameof(AutoChosenText));

                RefreshCarInformation();
            }
        }

        private void ServiceReg(object parameter)
        {
            if (_selectedCar == null)
            {
                _dialogService.ShowMessage(
                    "Lūdzu izvēlies auto no saraksta.");
                return;
            }

            if (_dialogService.ShowServiceRegistration(_selectedCar))
            {
                RefreshCarInformation();
            }
        }

        private async Task SearchVinAsync()
        {
            string vin = SearchVinText?.Trim();

            if (string.IsNullOrWhiteSpace(vin))
            {
                _dialogService.ShowMessage("Ievadi VIN numuru!");
                return;
            }

            try
            {
                VINdecoderServices decoder = new VINdecoderServices();

                VINDecoderResult result = await decoder.DecodeVinAsync(vin);

                AdditionalInfoText =
                    $"VIN: {vin}\n" +
                    $"Marka: {result.Make}\n" +
                    $"Modelis: {result.Model}\n" +
                    $"Gads: {result.Year}\n" +
                    $"Komplektācija: {result.Trim}\n" +
                    $"Virsbūve: {result.Body}\n" +
                    $"Transmisija: {result.Transmission}\n" +
                    $"Piedziņa: {result.Drivetrain}";
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage("Neizdevās atkodēt VIN: " + ex.Message);
            }
        }

        private void EditService(object parameter)
        {
            if (_selectedCar == null)
            {
                _dialogService.ShowMessage("Vispirms izvēlies automašīnu!");
                return;
            }

            if (SelectedService == null)
            {
                _dialogService.ShowMessage("Izvēlies servisa ierakstu!");
                return;
            }

            if (_dialogService.ShowEditService(SelectedService))
            {
                RefreshCarInformation();
            }
        }

        private void DeleteService(object parameter)
        {
            if (_selectedCar == null)
            {
                _dialogService.ShowMessage("Vispirms izvēlies automašīnu!");
                return;
            }

            if (SelectedService == null)
            {
                _dialogService.ShowMessage("Izvēlies servisa ierakstu!");
                return;
            }

            bool confirm = _dialogService.Confirm("Vai tiešām vēlies dzēst šo ierakstu?", "Apstiprināt");

            if (confirm)
            {
                _selectedCar.Servicehistory.Remove(SelectedService);

                SelectedService = null;

                RefreshCarInformation();

                _dialogService.ShowMessage("Servisa ieraksts veiksmīgi dzēsts!");
            }
        }
        private void AddFuel(object parameter)
        {
            if (_selectedCar == null)
            {
                _dialogService.ShowMessage(
                    "Vispirms izvēlies automašīnu!");
                return;
            }

            if (_dialogService.ShowAddFuel(_selectedCar))
            {
                RefreshCarInformation();
            }
        }

        private void RefreshCarInformation()
        {
            ServiceHistory.Clear();

            if (_selectedCar == null)
            {
                AdditionalInfoText = "";
                return;
            }

            foreach (ServiceRegistration service in _selectedCar.Servicehistory)
            {
                ServiceHistory.Add(service);
            }

            ShowCarInformation();
        }

        private void ShowCarInformation()
        {
            if (_selectedCar == null)
                return;

            StringBuilder info = new StringBuilder();

            info.AppendLine("AUTOMAŠĪNAS INFORMĀCIJA");
            info.AppendLine("----------------------------");
            info.AppendLine("Marka: " + _selectedCar.Brand);
            info.AppendLine("Modelis: " + _selectedCar.Model);
            info.AppendLine("VIN: " + _selectedCar.VIN);
            info.AppendLine("Reģistrācijas numurs: " + _selectedCar.RegistrationNumber);
            info.AppendLine("Tehniskā apskate: " + _selectedCar.TehnicalInspection);

            info.AppendLine();
            info.AppendLine("SERVISA VĒSTURE");
            info.AppendLine("----------------------------");

            if (_selectedCar.Servicehistory.Count == 0)
            {
                info.AppendLine("Nav reģistrētu servisa apmeklējumu.");
            }
            else
            {
                foreach (ServiceRegistration service in _selectedCar.Servicehistory)
                {
                    info.AppendLine("Remonts: " + service.repair);
                    info.AppendLine("Pilsēta: " + service.city);
                    info.AppendLine("Serviss: " + service.service);
                    info.AppendLine("Sākuma datums: " + service.startDate.ToString("dd.MM.yyyy"));
                    info.AppendLine("Beigu datums: " + service.finishDate.ToString("dd.MM.yyyy"));
                    info.AppendLine("Pagaidu automašīna: " +
                        (service.TemporaryCar ? "Pieprasīta" : "Nav pieprasīta"));
                    info.AppendLine("----------------------------");
                }
            }

            info.AppendLine();
            info.AppendLine("DEGVIELAS UZSKAITE");
            info.AppendLine("----------------------------");

            if (_selectedCar.FuelHistory.Count == 0)
            {
                info.AppendLine("Nav reģistrētu degvielas uzpildes ierakstu.");
            }
            else
            {
                foreach (FuelRecord fuel in _selectedCar.FuelHistory)
                {
                    info.AppendLine("Datums: " + fuel.Date.ToString("dd.MM.yyyy"));
                    info.AppendLine("Nobraukums: " + fuel.Kilometers + " km");
                    info.AppendLine("Uzpildītā degviela: " + fuel.Liters + " L");
                    info.AppendLine("Samaksāts: " + fuel.Cost.ToString("F2") + " EUR");
                    info.AppendLine("Patēriņš: " +
                        fuel.CalculateConsumption().ToString("F2") + " L/100 km");
                    info.AppendLine("Cena par litru: " +
                        fuel.CalculatePricePerLiter().ToString("F2") + " EUR");
                    info.AppendLine("----------------------------");
                }
            }

            if (_selectedCar.FuelHistory.Count > 0)
            {
                info.AppendLine();
                info.AppendLine("KOPĒJĀ STATISTIKA");
                info.AppendLine("----------------------------");
                info.AppendLine("Vidējais patēriņš: " +
                    _selectedCar.CalculateAverageFuelConsumption().ToString("F2") + " L/100 km");
                info.AppendLine("Kopējās izmaksas: " +
                    _selectedCar.CalculateTotalFuelCost().ToString("F2") + " EUR");
            }

            AdditionalInfoText = info.ToString();
        }
    }
}
