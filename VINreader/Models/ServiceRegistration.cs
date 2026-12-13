using System;
using System.Collections.Generic;
using System.Text;

namespace VINreader.Models
{
    public class ServiceRegistration
    {
        public string city {  get; set; }
        public string service {  get; set; }
        public string repair {  get; set; }
        public DateTime startDate { get; set; }
        public DateTime finishDate { get; set; }
        public bool TemporaryCar { get; set; }
        public string DisplayInfo
        {
            get
            {
                return repair + " - " + city + " - " + startDate.ToString("dd.MM.yyyy");
            }
        }

        public ServiceRegistration(string city, string service, string repair, DateTime startDate, DateTime finishDate)
        {
            this.city = city;
            this.service = service;
            this.repair = repair;
            this.startDate = startDate;
            this.finishDate = finishDate;
        }

        
    }
}
