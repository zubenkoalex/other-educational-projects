using WpfApp1.Model;
using WpfApp1.Model.Users;



namespace WpfApp1.DataContext
{
    public class ApplicationContext : IDisposable
    {

        private bool _isDisposed = false;

        private static ICollection<Shape> _shapes = new List<Shape>()
        {
            new Shape()
            {
                FIO = new FIO ("абдурозик", "Чмоня", "Иванович"),
                ProblemDescription = "1",
                EquipmentModel = "Model 1",
                PhoneNumber = "+777",
                EquipmentType = EquipmentType.УЗИ,
                TypeShapeStatus = TypeShapeStatus.New
            },

            new Shape()
            {
                FIO = new FIO ("Салфетка", "Иисус", "Богович"),
                ProblemDescription = "2",
                EquipmentModel = "Model 2",
                PhoneNumber = "+666",
                EquipmentType = EquipmentType.ИВЛ,
                TypeShapeStatus = TypeShapeStatus.New
            },

            new Shape()
            {
                FIO = new FIO ("Назаров", "Никитиа", "Всеволодович"),
                ProblemDescription = "3",
                EquipmentModel = "Model 3",
                PhoneNumber = "+?22299323",
                EquipmentType = EquipmentType.Кардиограф,
                TypeShapeStatus = TypeShapeStatus.New
            }
        };

        public ICollection<Shape> Shapes
        {
            get
            {
                return _shapes;
            }
            set
            {
                _shapes = value;
            }
        }

        private static ICollection<Role> _roles = new List<Role>()
        {
            new Role() { Id = 0, Value = "Admin"},
            new Role() { Id = 1, Value = "User"},
            new Role() { Id = 2, Value = "Engineer"}
        };

        public IEnumerable<Role> Roles
        {
            get
            {
                return _roles;
            }
        }

        private static ICollection<User> _users = new List<User>()
        {
            new User() {Id = 0, FIO = new FIO("Sergeev", "Sergey", "Sergeevich"), Login = "user1", Password = "1", Role = _roles.ElementAt(2)}
        };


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
