using AuthAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Users Table
        public DbSet<User> Users { get; set; }

        // Itineraries Table
        public DbSet<Itinerary> Itineraries { get; set; }

        // Shared Links Table
        public DbSet<SharedLink> SharedLinks { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User -> Itineraries (1 : Many)
            modelBuilder.Entity<Itinerary>()
                .HasOne(i => i.User)
                .WithMany(u => u.Itineraries)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Itinerary -> SharedLinks (1 : Many)
            modelBuilder.Entity<SharedLink>()
                .HasOne(s => s.Itinerary)
                .WithMany(i => i.SharedLinks)
                .HasForeignKey(s => s.ItineraryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Unique Public Token
            modelBuilder.Entity<SharedLink>()
                .HasIndex(s => s.PublicToken)
                .IsUnique();
        }
    }
}