using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using VINreader.Models;
using VINreader.ViewModels;
using VINreader.Views;
using VINreader.ViewModels;

namespace VINreader.Services
{
    public interface IDialogService
    {
        void ShowEditCar(Car car);
        void ShowAddCar();

        Car ShowYourCars();

        bool ShowServiceRegistration(Car car);

        bool ShowEditService(ServiceRegistration service);

        bool ShowAddFuel(Car car);

        void ShowMessage(string message);

        bool Confirm(string message, string title);
    }
    public class NavigationServices
    {
        private ContentControl _contentControl;

        public NavigationServices(ContentControl contentControl)
        {
            _contentControl = contentControl;
        }
        public void NavigateTo(UserControl view)
        {
            _contentControl.Content = view;
        }
    }
    public class UserServices
    {
        public static User CurrentUser {  get; set; }
        private static List<User> Users = new List<User>()
        {
            new User("admin", "12345", "Test")//hardcodooju vienu user prieks TESTIEM
        };

        public static void AddUser(string username, string password, string name)
        {
            Users.Add(new User(username, password, name));
        }
        public static User GetUser(string username)
        {
            return Users.FirstOrDefault(u => u.Username == username);
        }
    }
    public class CarServices
    {
        public static void AddCar(User user, string vin, string brand, string model, string registrationNumber, string tehnicalInspection)
        {
            user.Cars.Add(new Car(vin, brand, model, registrationNumber, tehnicalInspection));
        }
    }
    public class VINdecoderServices
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<VINDecoderResult> DecodeVinAsync(string vin)
        {
            vin = vin.Replace(" ", "").Replace("-", "").ToUpper();
            string url = $"https://open.wenmarpro.com/v1/vin/{Uri.EscapeDataString(vin)}";
            HttpResponseMessage response = await client.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("VIN dekodešanas kļūda: " + json);
            }
            VINDecoderResult result = JsonSerializer.Deserialize<VINDecoderResult>(json);
            if(result == null)
            {
                throw new Exception("Neizdevās nolasīt API atbidli");
            }
            return result;
        }
    }
    public class DialogService : IDialogService
    {
        public void ShowEditCar(Car car)
        {
            EditCarView window = new EditCarView(car, this);
            window.ShowDialog();
        }
        public void ShowAddCar()
        {
            AddCarView window = new AddCarView();
            window.Show();
        }

        public Car ShowYourCars()
        {
            YourCarsView window = new YourCarsView(this);

            if (window.ShowDialog() == true)
            {
                return ((YourCarsViewModel)window.DataContext).SelectedCar;
            }

            return null;
        }

        public bool ShowServiceRegistration(Car car)
        {
            ServiceRegView window = new ServiceRegView(car, this);
            return window.ShowDialog() == true;
        }

        public bool ShowEditService(ServiceRegistration service)
        {
            EditServiceView window = new EditServiceView(service, this);
            return window.ShowDialog() == true;
        }

        public bool ShowAddFuel(Car car)
        {
            AddFuelView window = new AddFuelView(car, this);
            return window.ShowDialog() == true;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }
        public bool Confirm(string message, string title)
        {
            MessageBoxResult result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }
    }
}
