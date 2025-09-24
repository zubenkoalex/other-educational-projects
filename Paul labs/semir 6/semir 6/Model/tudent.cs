using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semir_6.Model
{
     public class tudent : User
    {
        public int Id { get; set; }

        public string Group { get; set; }

        public override string ToString()
        {
            return $"{F} {L}: {Group}";
        }
    }
}
