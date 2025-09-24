using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace semir_6.Model
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public DateTime Start { get; set; }
        public int CountStudent { get { return Students != null ? Students.Count() : 0; } }
        List<tudent>? Students { get; set; }
        public Profesor? Profesor { get; set; }

    }
}
