using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [ForeignKey("User")]
        public string ClientEmail { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public virtual User? User { get; set; }
    }
}
