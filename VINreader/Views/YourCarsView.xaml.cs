using System.Windows;
using VINreader.Services;
using VINreader.ViewModels;

namespace VINreader.Views
{
    public partial class YourCarsView : Window
    {
        public YourCarsView(IDialogService dialogService)
        {
            InitializeComponent();

            YourCarsViewModel viewModel = new YourCarsViewModel(dialogService);

            DataContext = viewModel;

            viewModel.RequestClose += result =>
            {
                viewModel.StopTimer();
                DialogResult = result;
            };

            Closed += (sender, e) => viewModel.StopTimer();
        }
    }
}