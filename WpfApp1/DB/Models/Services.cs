using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.DB.Models
{
    class Services
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public int DevelopmentArea { get; set; }
        public int Duration { get; set; }
        public DateTime StartDate { get; set; }
        public int Price { get; set; }
        public int TypeOfTeam { get; set; }
        public int TeamCapacity { get; set; }
        public int AvailableSlots { get; set; }
        public string Image { get; set; }
    }
}
