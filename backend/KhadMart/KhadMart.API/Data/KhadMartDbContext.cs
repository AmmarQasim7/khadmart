using Microsoft.EntityFrameworkCore;
using KhadMart.API.Models;

namespace KhadMart.API.Data
{
    public class KhadMartDbContext : DbContext
    {
        public KhadMartDbContext(DbContextOptions<KhadMartDbContext> options) : base(options) { }

        // ✅ DbSets
        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Product> Products { get; set; }

        // ✅ Auto-update UpdatedAt on modification
        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Modified && entry.Properties.Any(p => p.Metadata.Name == "UpdatedAt"))
                {
                    entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
                }
            }
            return base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================
            // Farmer constraints
            // ============================
            modelBuilder.Entity<Farmer>()
                .HasIndex(f => f.CNIC).IsUnique();
            modelBuilder.Entity<Farmer>()
                .HasIndex(f => f.Mobile);
            modelBuilder.Entity<Farmer>()
                .Property(f => f.Role).HasDefaultValue("Farmer");
            modelBuilder.Entity<Farmer>()
                .Property(f => f.IsVerified).HasDefaultValue(false);
            modelBuilder.Entity<Farmer>()
                .Property(f => f.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Farmer>()
                .Property(f => f.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // ============================
            // Product constraints
            // ============================
            modelBuilder.Entity<Product>().ToTable("Products");

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Name);
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Region);
            modelBuilder.Entity<Product>()
                .Property(p => p.Category).HasConversion<string>();
            modelBuilder.Entity<Product>()
                .Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Product>()
                .Property(p => p.SubsidyRate).HasPrecision(5, 2);
            modelBuilder.Entity<Product>()
                .Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Product>()
                .Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // ============================
            // Booking relationships
            // ============================
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Farmer)
                .WithMany(f => f.Bookings)
                .HasForeignKey(b => b.FarmerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Product)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .Property(b => b.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Booking>()
                .Property(b => b.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // ============================
            // Payment relationships
            // ============================
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>()
                .Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Payment>()
                .Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // ============================
            // Notification relationships
            // ============================
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Farmer)
                .WithMany(f => f.Notifications)
                .HasForeignKey(n => n.FarmerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .Property(n => n.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Notification>()
                .Property(n => n.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}