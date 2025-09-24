using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Model.Users
{
    public class User
    {
        public int Id { get; set; }

        public FIO FIO { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public Role Role { get; set; }

        public override string ToString()
        {
            return $"{Id}: {FIO.ToString()}\n{Role}";
        }
    }
}
