using Microsoft.EntityFrameworkCore;
using PlumberBooking.API.Models;

namespace PlumberBooking.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>()
            .HasIndex(b => b.ServiceDate)
            .IsUnique();

        modelBuilder.Entity<Booking>()
            .Property(b => b.ServiceDate)
            .HasConversion(
                d => d.ToString("yyyy-MM-dd"),
                s => DateOnly.Parse(s));
    }
}