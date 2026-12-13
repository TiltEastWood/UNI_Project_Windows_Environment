using System;
using System.Globalization;
using System.Windows;
using VINreader.Models;
using VINreader.Services;
using VINreader.ViewModels;

namespace VINreader.Views
{
    public partial class AddFuelView : Window
    {
        public AddFuelView(Car selectedCar, IDialogService dialogService)
        {
            InitializeComponent();

            DataContext = new AddFuelViewModel(selectedCar, dialogService);

            FuelDatePicker.SelectedDate = DateTime.Today;
            FuelDatePicker.DisplayDateEnd = DateTime.Today;

            var viewModel = (AddFuelViewModel)DataContext;

            viewModel.RequestClose += result =>
            {
                DialogResult = result;
            };
        }
    }
}