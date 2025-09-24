using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_paul8.Model
{
    public class User
    {
        public int Id { get; set; }
        public string EmployId { get; set; }
        public string Password { get; set; }
        public Departament? Departament { get; set; } //свзяь с департаментом
        public string? Position { get; set; }
        public DateOnly? HireDate { get; set; }
        public decimal? Salary { get; set; }

        public ContactInfo? ContactInfo { get; set; }

        public WorkStatus WorkStatus { get; set; }


    }
}
