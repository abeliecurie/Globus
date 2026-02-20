using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace WpfApp1.DB.Models
{
    public class Applications
    {
        public string ClientName { get; set; } // добавил для поиска
        public int IdApplication { get; set; }
        public int IdService { get; set; }
        public int IdUser { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string ApplicationStatus { get; set; }
        public int NumberOfRequiredSpecialists { get; set; }
        public int Cost { get; set; }
        public string Description { get; set; }
    }
}
