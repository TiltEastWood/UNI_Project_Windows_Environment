using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace VINreader.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }

        public ObservableCollection<Car> Cars { get; set; } = new ObservableCollection<Car>()
        {
            new Car("FAKEVIN123173812", "BMW", "316", "NX5315", "12.5.2026")// hardcodojoj vienu car prieks Testiem
        };
        public User(string username, string password, string name)
        {
            Username = username;
            Password = password;
            Name = name;
        }

    }
}
