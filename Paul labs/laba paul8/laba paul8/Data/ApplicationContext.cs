using laba_paul8.Model;
using Microsoft.EntityFrameworkCore;

namespace laba_paul8.Data
{
    public class ApplicationContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Departament> Departaments { get; set; }
        public DbSet<ContactInfo> Contacts { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source = DataBase");
        }

        public ApplicationContext()
        {
            if (Database.EnsureCreated() == true)// если бд было до
            {

            }
            else
            { 

            }
            Users.Load();
            Departaments.Load();
            Contacts.Load();
        }
    }
}
