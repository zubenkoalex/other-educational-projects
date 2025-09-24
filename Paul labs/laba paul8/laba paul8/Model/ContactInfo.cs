using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace laba_paul8.Model
{
    public class ContactInfo
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone {  get; set; }
        public string? Telegramm { get; set; }
    }
}
