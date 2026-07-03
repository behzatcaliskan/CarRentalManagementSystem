using Microsoft.EntityFrameworkCore;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Data.Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>().HasData(
                new AppUser
                {
                    Id = 1,
                    FullName = "Admin Kullanıcı",
                    Email = "admin@gmail.com",
                    Password = "123456",
                    Role = "Admin",
                    CreatedDate = new DateTime(2026, 1, 1)
                },
                new AppUser
                {
                    Id = 2,
                    FullName = "Normal Kullanıcı",
                    Email = "user@gmail.com",
                    Password = "123456",
                    Role = "User",
                    CreatedDate = new DateTime(2026, 1, 1)
                }
            );
        }
    }
}