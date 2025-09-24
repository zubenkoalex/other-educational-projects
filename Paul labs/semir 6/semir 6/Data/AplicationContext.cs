using Microsoft.EntityFrameworkCore;
using semir_6.Model;

namespace semir_6.Data
{
    public class AplicationContext: DbContext
    {
        public DbSet<tudent> Students { get; set; }
        public DbSet<Profesor> Profesor { get; set; }
        public DbSet<Course> Course { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=databse.db");
        }
        public AplicationContext()
        {
            if(Database.EnsureCreated() == true)
            {
                //если создана бд
                Students.Load();
                Profesor.Load();
                Course.Load();
                Profesor.AddRange(_profesors);
                Students.AddRange(_students);
                SaveChanges();
            }
            else
            {
                Students.Load();
                Profesor.Load();
                Course.Load();
            }
        }

        private List<Profesor> _profesors = new()
        {
            new Profesor {
            F = "тфьу",
            L = "mame_2",
            P = "dsds",
            DateBerth = DateOnly.FromDateTime(DateTime.Now),
            },
            new Profesor {
            F = "ddes",
            L = "32",
            P = "dsc",
            DateBerth = DateOnly.FromDateTime(DateTime.Now),
            }
        };
        private List<tudent> _students = new()
        {
            new  tudent {
            F = "тфьу",
            L = "mame_2",
            P = "dsds",
            DateBerth = DateOnly.FromDateTime(DateTime.Now),
            Group ="202",
            },
            new tudent {
            F = "ddes",
            L = "32",
            P = "dsc",
            DateBerth = DateOnly.FromDateTime(DateTime.Now),
            Group = "202"
            }
        };
    }

}
