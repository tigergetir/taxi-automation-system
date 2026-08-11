using Microsoft.EntityFrameworkCore;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Data;

/// <summary>
/// Uygulama veritabanı bağlam sınıfı.
/// EF Core Code First yaklaşımı ile MS SQL Server'a bağlanır.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Taxi> Taxis => Set<Taxi>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Shift> Shifts => Set<Shift>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- User Konfigürasyonu ----
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Role).HasDefaultValue("Operator");
            entity.Property(u => u.IsActive).HasDefaultValue(true);
        });

        // ---- Taxi Konfigürasyonu ----
        modelBuilder.Entity<Taxi>(entity =>
        {
            entity.HasIndex(t => t.PlateNumber).IsUnique();
            entity.Property(t => t.IsActive).HasDefaultValue(true);

            entity.HasOne(t => t.Driver)
                  .WithMany() // A driver can have many taxis or we can just leave it unmapped on the Driver side
                  .HasForeignKey(t => t.DriverId)
                  .OnDelete(DeleteBehavior.SetNull); // If driver is deleted, remove assignment
        });

        // ---- Driver Konfigürasyonu ----
        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasIndex(d => d.LicenseNumber).IsUnique();
            entity.Property(d => d.IsActive).HasDefaultValue(true);
        });

        // ---- Shift Konfigürasyonu ----
        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasOne(s => s.Taxi)
                  .WithMany(t => t.Shifts)
                  .HasForeignKey(s => s.TaxiId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Driver)
                  .WithMany(d => d.Shifts)
                  .HasForeignKey(s => s.DriverId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(s => s.TotalIncome).HasColumnType("decimal(18,2)");
            entity.Property(s => s.FuelExpense).HasColumnType("decimal(18,2)");
        });

        // ---- Seed Data: Varsayılan Admin Kullanıcı ----
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Username = "admin",
            FullName = "Sistem Yöneticisi",
            PasswordHash = "$2a$11$Ud2nHw4YtTOEONlwSL14KuYTLsHs5DHeMuDPY25SwIVaAAqYzLC2e", // Pre-computed hash for 'admin123'
            Role = "Admin",
            IsActive = true,
            CreatedBy = "System",
            CreatedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
