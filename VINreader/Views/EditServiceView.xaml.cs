using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for EditServiceView.xaml
    /// </summary>
    public partial class EditServiceView : Window
    {
        public EditServiceView(
            ServiceRegistration service,
            IDialogService dialogService)
        {
            InitializeComponent();

            EditServiceViewModel viewModel =
                new EditServiceViewModel(service, dialogService);

            DataContext = viewModel;

            viewModel.RequestClose += result =>
            {
                DialogResult = result;
            };
        }
    }
}
