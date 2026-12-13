using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace VINreader.Models
{
    public class Car : INotifyPropertyChanged
    {
        public string VIN {  get; set; }
        public string Brand {  get; set; }
        public string Model {  get; set; }
        public string RegistrationNumber {  get; set; }
        public string TehnicalInspection { get; set; }
        private Brush _inspectionBackground = Brushes.LightGray;

        public Brush InspectionBackground
        {
            get => _inspectionBackground;
            set
            {
                _inspectionBackground = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Car(string vin, string brand, string model, string registrationNumber, string tehnicalInspection)
        {
            VIN = vin;
            Brand = brand;
            Model = model;
            RegistrationNumber = registrationNumber;
            TehnicalInspection = tehnicalInspection;
        }
        public ObservableCollection<ServiceRegistration> Servicehistory { get; set; } = new ObservableCollection<ServiceRegistration>();
        public ObservableCollection<FuelRecord> FuelHistory { get; set; } = new ObservableCollection<FuelRecord>();
        public double CalculateAverageFuelConsumption()
        {
            double totalKilometers = 0;
            double totalLiters = 0;

            foreach (FuelRecord fuel in FuelHistory)
            {
                totalKilometers += fuel.Kilometers;
                totalLiters += fuel.Liters;
            }

            if (totalKilometers == 0)
                return 0;

            return (totalLiters / totalKilometers) * 100;
        }

        public double CalculateTotalFuelCost()
        {
            double totalCost = 0;

            foreach (FuelRecord fuel in FuelHistory)
            {
                totalCost += fuel.Cost;
            }

            return totalCost;
        }
    }
}
