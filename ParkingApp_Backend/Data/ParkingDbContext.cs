using Microsoft.EntityFrameworkCore;
using ParkingApp.Model;

public class ParkingDbContext : DbContext
{
    public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options)
    {
    }

    public DbSet<ParkingLot> ParkingLots { get; set; }
    public DbSet<ParkingSpot> ParkingSpots { get; set; }
    public DbSet<SpotStatusHistory> SpotStatusHistories { get; set; }
    public DbSet<SpotOccupancy> SpotOccupancies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ParkingLot
        modelBuilder.Entity<ParkingLot>()
            .HasMany(l => l.Spots)
            .WithOne(s => s.ParkingLot)
            .HasForeignKey(s => s.ParkingLotId)
            .OnDelete(DeleteBehavior.Cascade);

        // ParkingSpot
        modelBuilder.Entity<ParkingSpot>()
            .HasIndex(s => new { s.ParkingLotId, s.SpotNumber })
            .IsUnique();

        modelBuilder.Entity<ParkingSpot>()
            .HasMany(s => s.StatusHistories)
            .WithOne(h => h.ParkingSpot)
            .HasForeignKey(h => h.ParkingSpotId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ParkingSpot>()
            .HasMany(s => s.Occupancies)
            .WithOne(o => o.ParkingSpot)
            .HasForeignKey(o => o.ParkingSpotId)
            .OnDelete(DeleteBehavior.Cascade);

        // SpotStatusHistory
        modelBuilder.Entity<SpotStatusHistory>()
            .Property(h => h.ChangeDate)
            .HasDefaultValueSql("GETUTCDATE()");

        // SpotOccupancy
        modelBuilder.Entity<SpotOccupancy>()
            .Property(o => o.Cost)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<ParkingLot>()
            .Property(p => p.HourlyRate)
            .HasColumnType("decimal(10,2)");

        base.OnModelCreating(modelBuilder);
    }
}