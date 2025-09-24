using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp7.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public string FIO { get; set; }
        public string PhoneNumber { get; set; }
        public Role Role { get; set; }

        public override string ToString()
        {
            return $"{Id}: {FIO}";
        }
    }
}
