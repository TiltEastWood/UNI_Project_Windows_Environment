using System;

namespace VINreader.Models
{
    public class FuelRecord
    {
        public DateTime Date { get; set; }
        public double Kilometers { get; set; }
        public double Liters { get; set; }
        public double Cost { get; set; }

        public FuelRecord(DateTime date, double kilometers, double liters, double cost)
        {
            Date = date;
            Kilometers = kilometers;
            Liters = liters;
            Cost = cost;
        }

        public double CalculateConsumption()
        {
            if (Kilometers <= 0)
                return 0;

            return (Liters / Kilometers) * 100;
        }

        public double CalculatePricePerLiter()
        {
            if (Liters <= 0)
                return 0;

            return Cost / Liters;
        }
    }
}
