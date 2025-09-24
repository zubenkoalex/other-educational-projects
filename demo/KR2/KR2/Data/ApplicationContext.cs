using System.Windows;
using Azure.Core;
using KR2.Model;
using Microsoft.EntityFrameworkCore;

namespace KR2.Data
{
    public class ApplicationContext:DbContext
    {
        public ApplicationContext()
        {
            if (Database.EnsureCreated() == true)
            {
                Bids.AddRange(_bids);
                SaveChanges();
                Users.Load();
                Bids.Load();
            }
            else
            {
                Users.Load();
                Bids.Load();
            }
        }

        public DbSet<Bid> Bids { get; set; }
        public DbSet<User> Users { get; set; }
        


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = Santiago; Database = KR2; Trusted_Connection = true; MultipleActiveResultSets = true; TrustServerCertificate = true; encrypt = false");
        }
        private static List<User> _users = new()
        {
            new User()
            {
                Id = 1,
                Login = "1",
                Password = "1",
                RegistrarionDate = DateOnly.FromDateTime(DateTime.Now),
                FIO = "Ivanov Ivan Ivanovich",
                PhoneNumber = "+79235632013"
            },
            new User()
            {
                Id = 2,
                Login = "2",
                Password = "2",
                RegistrarionDate = DateOnly.FromDateTime(DateTime.Now),
                FIO = "Smirnov Alexey Alexeevich",
                PhoneNumber = "+79652306390"
            }
        };
        private static List<Bid> _bids = new()
        {
            new Bid()
            {
                Id = 1,
                Article = "120",
                ShortDescription = "Description 1",
                Type = "Type 1",
                Description = "Problem description 1",
                DateAdded = DateOnly.FromDateTime(DateTime.Now),
                Status = Status.Process
            },
            new Bid()
            {
                Id = 2,
                Article = "230",
                ShortDescription = "Description 2",
                Type = "Type 2",
                Description = "Problem description 3",
                DateAdded = DateOnly.FromDateTime(DateTime.Now),
                Status = Status.Work
            },
            new Bid()
            {
                Id = 3,
                Article = "440",
                ShortDescription = "Description 3",
                Type = "Type 3",
                Description = "Problem description 3",
                DateAdded = DateOnly.FromDateTime(DateTime.Now),
                Status = Status.Completed
            },
        };
    }
    

    

}
