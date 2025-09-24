using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Models
{
    public class User
    {
        private static int _lastId = 0;
        public int Id { get; set; }

        public string Name { get; set; } 

        public string Surname { get; set; }

        public string Lastname { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public Roles Roles { get; set; }

        public string email { get; set; }

        public string NumPhone { get; set; }

        public string Adress { get; set; }

        public User()
        {
            Id = ++_lastId;
        }

        public override string ToString()
        {
            return $"{Id}: {Login.ToString()}\n{Roles}";
        }
    }
}
