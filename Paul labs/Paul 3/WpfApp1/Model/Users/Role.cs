using WpfApp1.Model;
using WpfApp1.Model.Users;

namespace WpfApp1.Model.Users
{
    public class Role
    {
        public int Id { get; set; }

        public string Value { get; set; }

        public override string ToString()
        {
            return $"{Id} - {Value}";
        }
    }
}
