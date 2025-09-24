using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Identity.Client;

namespace Laba4.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [ForeignKey("CarMark")]
        public int CarMarkId { get; set; }

        [ForeignKey("Client")]
        public int ClientId  { get; set; }
        public string CarNumber { get; set; }
        public string InsurancePolicyNumber { get; set; }
        public virtual CarMark? CarMark { get; set; }
        public virtual Client? Client { get; set; }

    }
}
