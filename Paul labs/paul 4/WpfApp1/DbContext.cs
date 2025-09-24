using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;
using WpfApp1.Models;

namespace WpfApp1
{
    public class DbContext : IDisposable
    {

    private bool _isDisposed = false;

      

        

    private static ICollection<Roles> _roles = new List<Roles>()
    {
        new Roles() { Id = 0, Value = "Admin"},
        new Roles() { Id = 1, Value = "User"},
        new Roles() { Id = 2, Value = "Engineer"}
    };

    public IEnumerable<Roles> Roles
    {
        get
        {
            return _roles;
        }
    }

    private static ICollection<User> _users = new List<User>();


        public ICollection<User> Users
        {
            get
            {
                return _users;
            }
            set
            {
                _users = value;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
            }
        }
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);

        }

    }
}
