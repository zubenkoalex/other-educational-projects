using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KR2.Model
{
    public class Bid
    {
        public int Id { get; set; }
        public string Article {  get; set; }
        public string ShortDescription { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public DateOnly DateAdded { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public Status Status { get; set; }
        public User? User { get; set; }

    }
}

