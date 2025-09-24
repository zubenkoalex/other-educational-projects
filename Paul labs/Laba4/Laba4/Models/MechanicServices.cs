using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Models
{
    public class MechanicServices
    {
        [Key]
        public int MechanicServicesId { get; set; }

        [ForeignKey("Mechanic")]
        public int MechanicId { get; set; }

        [ForeignKey("Service")]
        public int ServiceId { get; set; }
        public virtual Mechanic? Mechanic { get; set; }
        public virtual Service? Service { get; set; }

    }
}
