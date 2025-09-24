using Laba4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;   
        public DbSet<Admin> Admins { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Car> Cars { get; set; } = null!;
        public DbSet<CarMark> CarMarks { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<CompletedService> CompletedServices { get; set; } = null!;
        public DbSet<Mechanic> Mechanics { get; set; } = null!;
        public DbSet<MechanicServices> MechanicsServices { get; set;} = null!;
        public DbSet<Orders> Orders { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;

        public ApplicationContext() => Database.EnsureCreated();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Santiago;Database=service1;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true;encrypt=false");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>()
                .HasOne(c =>c.User)
                .WithMany()
                .HasForeignKey(c => c.ClientEmail)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Admin>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.AdminEmail)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Mechanic>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.MechanicEmail)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.CarMark)
                .WithMany()
                .HasForeignKey(c => c.CarMarkId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Client)
                .WithMany()
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MechanicServices>()
                .HasOne(c => c.Mechanic)
                .WithMany()
                .HasForeignKey(c => c.MechanicId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MechanicServices>()
                .HasOne(c => c.Service)
                .WithMany()
                .HasForeignKey(c => c.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasOne(c => c.Role)
                .WithMany()
                .HasForeignKey(c => c.RoleName)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CompletedService>()
                .HasOne(c => c.Orders)
                .WithMany()
                .HasForeignKey(c => c.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CompletedService>()
                .HasOne(c => c.Service)
                .WithMany()
                .HasForeignKey(c => c.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Orders>()
                .HasOne(c => c.Client)
                .WithMany()
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleName = "admin" },
                new Role { RoleName = "mechanic" },
                new Role { RoleName = "client" });

            modelBuilder.Entity<User>().HasData(
                new User { UserEmail = "admin", Password = "admin", RoleName = "admin" },
                new User { UserEmail = "mechanic", Password = "mechanic", RoleName = "mechanic" },
                new User { UserEmail = "client", Password = "client", RoleName = "client" });
        }
    }
}
