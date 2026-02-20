using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.DB.Models
{
    class Users
    {
        public int Id { get; set; }
        public string Role { get; set; }
        public string SNP { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Company { get; set; }
        public string ContactMail { get; set; }
    }
}
