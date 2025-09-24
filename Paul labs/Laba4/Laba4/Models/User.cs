using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Models
{
    public class User
    {
        [Key]

        [EmailAddress]
        public string? UserEmail { get; set; }

        [ForeignKey("Role")]
        public string RoleName { get; set; }
        public string? Password { get; set; }
        public virtual Role? Role { get; set; }

    }
}
