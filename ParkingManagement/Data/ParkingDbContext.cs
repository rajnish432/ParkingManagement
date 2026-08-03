using Microsoft.EntityFrameworkCore;
using ParkingManagement.Models;

namespace ParkingManagement.Data
{
    public class ParkingDbContext : DbContext
    {
        public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ParkingSpace> ParkingSpaces { get; set; }
        public DbSet<ParkingBooking> parkingBookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ParkingSpace>().HasData(
                new ParkingSpace { Id=1,ParkingNumber="P001",VehicleType="2W",isOccupied=false },
                new ParkingSpace { Id=2,ParkingNumber="P002",VehicleType="2W",isOccupied=false },
                new ParkingSpace { Id=3,ParkingNumber="P003",VehicleType="2W",isOccupied=false },
                new ParkingSpace { Id=4,ParkingNumber="P004",VehicleType="4W",isOccupied=false },
                new ParkingSpace { Id=5,ParkingNumber="P005",VehicleType="4W",isOccupied=false },
                new ParkingSpace { Id=6,ParkingNumber="P006",VehicleType="4W",isOccupied=false 
                });
        }

    }
}
