using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VINreader.Models;
using VINreader.Services;
using VINreader.ViewModels;

namespace VINreader.Views
{
    /// <summary>
    /// Interaction logic for ServiceRegView.xaml
    /// </summary>
    public partial class ServiceRegView : Window
    {
        public ServiceRegView(Car selectedCar, IDialogService dialogService)
        {
            InitializeComponent();

            ServiceRegViewModel viewModel = new ServiceRegViewModel(selectedCar, dialogService);

            DataContext = viewModel;

            viewModel.RequestClose += result =>
            {
                DialogResult = result;
            };

            DateRegisterComboBox.BlackoutDates.AddDatesInPast();

            DateTime endDate = DateTime.Today.AddYears(5);

            for (DateTime day = DateTime.Today; day <= endDate; day = day.AddDays(1))
            {
                if (day.DayOfWeek == DayOfWeek.Saturday ||
                    day.DayOfWeek == DayOfWeek.Sunday)
                {
                    DateRegisterComboBox.BlackoutDates.Add(new CalendarDateRange(day, day));
                }
            }
        }
    }
}
