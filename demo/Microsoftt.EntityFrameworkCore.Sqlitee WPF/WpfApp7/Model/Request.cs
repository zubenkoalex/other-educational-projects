using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp7.Model
{
    public class Request
    {
        public int Id { get; set; }
        public string Article {  get; set; }
        public Type Type { get; set; }
        public string Description { get; set; }
        public DateOnly IssueDate { get; set; }
        public Status Status { get; set; }
        public User? User { get; set; }
    }
}
