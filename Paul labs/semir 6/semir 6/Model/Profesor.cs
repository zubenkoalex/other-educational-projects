using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace semir_6.Model
{
    public class Profesor: User
    {
        public int Id { get; set; }

        public override string ToString()
        {
            return $"{F} {L}: {P}";
        }
    }
}
