using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp7.Model;
using Type = WpfApp7.Model.Type;

namespace WpfApp7.Data
{
    public class ApplicationContext: DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Request> Requests { get; set; }

        public ApplicationContext()
        {   
            if (Database.EnsureCreated() == true)
            {
                Roles.AddRange(CreateRole());
                Users.AddRange(CreateUser());
                Requests.AddRange(CreateRequest());
                SaveChanges();
            }

            Roles.Load();
            Users.Load();
            Requests.Load();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data source=Database");
        }

        private List<Role> CreateRole()
        {
            return new List<Role>()
            {
                new Role(){Id = 1, Name = "Admin"},
                new Role(){Id = 2, Name = "User" }
            };
        }

        private List<User> CreateUser()
        {
            return new List<User>
            {
                new User()
                {
                    Login = "admin",
                    Password = "admin",
                    RegistrationDate = DateOnly.FromDateTime(DateTime.Now),
                    FIO = "Ivanov Ivan Ivanovich",
                    PhoneNumber = "1234567890",
                    Role = Roles.Local.FirstOrDefault(q => q.Id == 1)
                },

                new User()
                {
                    Login = "user",
                    Password = "user",
                    RegistrationDate = DateOnly.FromDateTime(DateTime.Now),
                    FIO = "Alexeev Alexey Alexeevich",
                    PhoneNumber = "344567975",
                    Role = Roles.Local.FirstOrDefault(q => q.Id == 2)
                }
            };
        }

        private List<Request> CreateRequest()
        {
            return new List<Request>
            {
                new Request()
                {
                    Article = "111",
                    Type = Type.Barbell,
                    Description = "Description 1",
                    IssueDate = DateOnly.FromDateTime(DateTime.Now),
                    Status = Status.New
                },

                new Request()
                {
                    Article = "222",
                    Type = Type.Dumbbell,
                    Description = "Description 2",
                    IssueDate = DateOnly.FromDateTime(DateTime.Now),
                    Status = Status.Process
                },

                new Request()
                {
                    Article = "333",
                    Type = Type.Ball,
                    Description = "Description 3",
                    IssueDate = DateOnly.FromDateTime(DateTime.Now),
                    Status = Status.Completed
                }
            };
        }
    }
}
