using Microsoft.EntityFrameworkCore;
using pruebaDuvan.Models;

namespace pruebaDuvan.DATA;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<SportsSpace> SportsSpaces { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // relations
       modelBuilder.Entity<Reservation>()
           .HasOne(r => r.user)
           .WithMany(u => u.reservations)
           .HasForeignKey(r => r.userId)
           .OnDelete(DeleteBehavior.Restrict);
       
       modelBuilder.Entity<Reservation>()
           .HasOne(r => r.SportSpace)
           .WithMany(s => s.reservations)
           .HasForeignKey(r => r.SportSpaceId)
           .OnDelete(DeleteBehavior.Restrict);
       
       
       modelBuilder.Entity<User>(entity =>
       {
           entity.HasIndex(u => u.Email).IsUnique();
       });
       
       
        
    }
}