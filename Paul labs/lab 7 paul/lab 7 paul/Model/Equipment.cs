using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace lab_7_paul.Model
{
    public class Equipment
    {
        public int Id {  get; set; }
        public DateTime Dateadd { get; set; }
        public Types Type { get; set; }
        public Status Status { get; set; }
        public string Models { get; set; }
        public string Description { get; set; }
        public string Client { get; set; }
        public string NumberPhone { get; set; }
        public Master? Master { get; set; }
        public Equipment() { }

        public override string ToString()
        {
            return $"{Id}:{Type}";
        }



    }
}
