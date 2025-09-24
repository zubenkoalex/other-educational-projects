using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Models
{
    public class Orders
    {
        [Key]
        public int OrdersId { get; set; }

        [ForeignKey("CLient")]
        public int ClientId { get; set; }
        public DateOnly CreationDate { get; set; }
        public string ExecutionTime { get; set; }
        public string Status {  get; set; }
        public virtual Client? Client { get; set; }
    }
}
