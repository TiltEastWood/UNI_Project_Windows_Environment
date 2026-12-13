using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VINreader.Services;
using VINreader.ViewModels;

namespace VINreader.Views
{
    /// <summary>
    /// Interaction logic for AddCarView.xaml
    /// </summary>
    public partial class AddCarView : Window
    {
        public AddCarView()
        {
            InitializeComponent();

            AddCarViewModel viewModel = new AddCarViewModel();

            DataContext = viewModel;

            viewModel.RequestClose += () => this.Close();
        }
    }
}