using Microsoft.EntityFrameworkCore;
using SmartParking.Core.Entities;

namespace SmartParkingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ParkingSlot> ParkingSlots { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Sensor> Sensors { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ChatbotLog> ChatbotLogs { get; set; }
        public DbSet<AdminReport> AdminReports { get; set; }
        public DbSet<CheckInOutLog> CheckInOutLogs { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        // Parking Slot
            modelBuilder.Entity<ParkingSlot>()
        .HasOne(p => p.Sensor)
        .WithOne(s => s.ParkingSlot)
        .HasForeignKey<ParkingSlot>(p => p.SensorId);
            base.OnModelCreating(modelBuilder);

        // Rating
            modelBuilder.Entity<Rating>()
        .HasOne(r => r.User)
        .WithMany(u => u.Ratings)
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.NoAction); // FIX HERE

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Reservation)
                .WithOne(r => r.Rating)
                .HasForeignKey<Rating>(r => r.ReservationId)
                .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}
