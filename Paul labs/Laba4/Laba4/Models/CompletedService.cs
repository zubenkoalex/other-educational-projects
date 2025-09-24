using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Models
{
    public class CompletedService
    {
        [Key]
        public int CompletedServiceId { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [ForeignKey("Service")]
        public int ServiceId { get; set; }

        [ForeignKey("Mechanic")]
        public int MechanicId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public virtual Mechanic? Mechanic { get; set; }
        public virtual Orders? Orders { get; set; }
        public virtual Service? Service { get; set; }

    }
}
