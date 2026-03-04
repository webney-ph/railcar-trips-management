using Microsoft.EntityFrameworkCore;
using RailCar.Core.Models.Entities;

namespace RailCar.DataStore;

public class RailCarDbContext : DbContext
{
    public RailCarDbContext(DbContextOptions<RailCarDbContext> options) : base(options)
    {
    }

    public DbSet<City> Cities { get; set; }
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<Event> Events { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.TimeZone).HasMaxLength(100);
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EquipmentId).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.EquipmentId).IsUnique();
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.Equipment)
                .WithMany(e => e.Trips)
                .HasForeignKey(e => e.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.OriginCity)
                .WithMany()
                .HasForeignKey(e => e.OriginCityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DestinationCity)
                .WithMany()
                .HasForeignKey(e => e.DestinationCityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.Trip)
                .WithMany(t => t.Events)
                .HasForeignKey(e => e.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.City)
                .WithMany()
                .HasForeignKey(e => e.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.EquipmentId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.EventCode).IsRequired().HasMaxLength(10);
            entity.Property(e => e.EventDescription).IsRequired().HasMaxLength(100);
        });
    }
}
