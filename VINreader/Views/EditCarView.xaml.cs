using System.Windows;
using VINreader.Models;
using VINreader.Services;
using VINreader.ViewModels;

namespace VINreader.Views
{
    public partial class EditCarView : Window
    {
        public EditCarView(Car selectedCar, IDialogService dialogService)
        {
            InitializeComponent();

            EditCarViewModel viewModel = new EditCarViewModel(selectedCar, dialogService);

            DataContext = viewModel;

            viewModel.RequestClose += result =>
            {
                DialogResult = result;
            };
        }
    }
}