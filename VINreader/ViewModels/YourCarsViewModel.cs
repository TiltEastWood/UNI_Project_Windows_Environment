using System;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Threading;
using VINreader.Models;
using VINreader.Services;

namespace VINreader.ViewModels
{
    public class YourCarsViewModel : BaseViewModel
    {
        private readonly IDialogService _dialogService;
        private readonly DispatcherTimer _timer;
        private bool _isOrange;

        private Car _selectedCar;

        public ObservableCollection<Car> Cars => UserServices.CurrentUser.Cars;

        public Car SelectedCar
        {
            get => _selectedCar;
            set
            {
                _selectedCar = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand ConfirmCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand EditCommand { get; }

        public event Action<bool> RequestClose;

        public YourCarsViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;

            ConfirmCommand = new RelayCommand(ConfirmCar);
            DeleteCommand = new RelayCommand(DeleteCar);
            EditCommand = new RelayCommand(EditCar);

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(500);
            _timer.Tick += WarningInspection;
            _timer.Start();
        }

        private void ConfirmCar(object parameter)
        {
            if (SelectedCar == null)
            {
                _dialogService.ShowMessage("Vispirms izvēlies auto!");
                return;
            }

            _timer.Stop();
            RequestClose?.Invoke(true);
        }

        private void DeleteCar(object parameter)
        {
            if (SelectedCar == null)
            {
                _dialogService.ShowMessage("Izvēlies auto, lai to varētu izdzēst!");
                return;
            }

            Cars.Remove(SelectedCar);
            SelectedCar = null;

            _dialogService.ShowMessage("Auto ir izdzēsts!");
        }

        private void EditCar(object parameter)
        {
            if (SelectedCar == null)
            {
                _dialogService.ShowMessage("Vispirms izvēlies auto, ko rediģēt!");
                return;
            }

            _dialogService.ShowEditCar(SelectedCar);
        }

        private void WarningInspection(object sender, EventArgs e)
        {
            _isOrange = !_isOrange;

            foreach (Car car in Cars)
            {
                if (DateTime.TryParse(car.TehnicalInspection, out DateTime inspectionDate))
                {
                    int daysLeft = (inspectionDate.Date - DateTime.Today).Days;

                    if (daysLeft < 0)
                    {
                        car.InspectionBackground = Brushes.Red;
                    }
                    else if (daysLeft <= 30)
                    {
                        car.InspectionBackground = _isOrange
                            ? Brushes.Red
                            : Brushes.Orange;
                    }
                    else
                    {
                        car.InspectionBackground = Brushes.LightGray;
                    }
                }
                else
                {
                    car.InspectionBackground = Brushes.LightGray;
                }
            }
        }

        public void StopTimer()
        {
            _timer.Stop();
        }
    }
}
