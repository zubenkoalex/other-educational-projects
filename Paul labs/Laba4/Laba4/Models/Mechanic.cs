using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Models
{
    public class Mechanic
    {
        [Key]
        public int MechanicId { get; set; }

        [ForeignKey("User")]
        public string MechanicEmail { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public DateOnly LastLogin { get; set; }
        public virtual User? User { get; set; }
    }
}
