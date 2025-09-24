using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab_7_paul.Model;
using Microsoft.EntityFrameworkCore;

namespace lab_7_paul.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Master> Master { get; set; }

        public ApplicationContext() 
        {
            if (Database.EnsureCreated() == true)
            {
                Equipment.AddRange(_eqip);
                Master.AddRange(_master);
                SaveChanges();
                Equipment.Load();
                Master.Load();
            }
            else
            {
                Equipment.Load();
                Master.Load();
            }
        }

        private List<Equipment> _eqip = new()
       {
           new Equipment()
           {
               Id = 1,
               Dateadd = DateTime.Now,
               Type = Types.Кардиограф,
               Status = Status.Новая,
               Models = "111",
               Description="sdsdsds",
               Client="Сан саныч",
               NumberPhone="28282",
           },
           new Equipment()
           {
               Id = 2,
               Dateadd = DateTime.Now,
               Type = Types.Узи,
               Status = Status.Впроцессе,
               Models = "1112",
               Description="sdsdsds",
               Client="Кузьма Никитич",
               NumberPhone="28282",
           },new Equipment()
           {
               Id = 3,
               Dateadd = DateTime.Now,
               Type = Types.Ренгтег,
               Status = Status.Завершена,
               Models = "1113",
               Description="sdsdsds",
               Client="Сан Паныч",
               NumberPhone="28282",
           },
           
       };
        private List<Master> _master = new()
        {
            new Master()
            {
                Id = 1,
                Name = "Саня",
                Email="Zapupass@mail.com",
                Password="scsdcscw",
                
            },
            new Master()
            {
                Id = 2,
                Name = "Миша",
                Email="Zapupasывывs@mail.com",
                Password="dsdadsc",
            }
        };
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=databse.dat");
        }
    }
}
