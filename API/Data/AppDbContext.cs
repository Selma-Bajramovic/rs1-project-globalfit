using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Data;

public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Photo> Photos { get; set; }
    public DbSet<TrainingReservation> TrainingReservations { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed roles
        modelBuilder.Entity<IdentityRole>()
            .HasData(
                new IdentityRole { Id = "member-id", Name = "Member", NormalizedName = "MEMBER" },
                new IdentityRole { Id = "moderator-id", Name = "Moderator", NormalizedName = "MODERATOR" },
                new IdentityRole { Id = "admin-id", Name = "Admin", NormalizedName = "ADMIN" }
            );

        // Unique email index
        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // AppUser -> Photos relationship
        modelBuilder.Entity<AppUser>()
            .HasMany(u => u.Photos)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // AppUser -> TrainingReservations relationship
        modelBuilder.Entity<AppUser>()
            .HasMany(u => u.TrainingReservations)
            .WithOne(tr => tr.User!)
            .HasForeignKey(tr => tr.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // DateOnly and TimeOnly converters for SQL Server
        var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
            v => v.ToDateTime(TimeOnly.MinValue),
            v => DateOnly.FromDateTime(v)
        );

        var timeOnlyConverter = new ValueConverter<TimeOnly, TimeSpan>(
            v => v.ToTimeSpan(),
            v => TimeOnly.FromTimeSpan(v)
        );

        // TrainingReservation configuration
        modelBuilder.Entity<TrainingReservation>(e =>
        {
            e.Property(x => x.Date).HasConversion(dateOnlyConverter);
            e.Property(x => x.StartTime).HasConversion(timeOnlyConverter);
            e.Property(x => x.EndTime).HasConversion(timeOnlyConverter);
            e.HasIndex(x => new { x.TrainerName, x.Date, x.StartTime }).IsUnique();
        });

        // Photo configuration
        modelBuilder.Entity<Photo>(e =>
        {
            e.HasIndex(p => p.AppUserId);
        });

        // Product configuration
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Name);
        });

        // ProductCategory configuration
        modelBuilder.Entity<ProductCategory>(e =>
        {
            e.HasIndex(x => x.Name).IsUnique();
        });

        // Order configuration
        modelBuilder.Entity<Order>(e =>
        {
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.DeliveryFee).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.User)
             .WithMany()
             .HasForeignKey(x => x.AppUserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Items)
             .WithOne(i => i.Order)
             .HasForeignKey(i => i.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.Ignore(x => x.Subtotal);
            e.HasOne(x => x.Product)
             .WithMany()
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Favorite configuration
        modelBuilder.Entity<Favorite>(e =>
        {
            e.HasOne(x => x.User)
             .WithMany()
             .HasForeignKey(x => x.AppUserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product)
             .WithMany()
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.AppUserId, x.ProductId }).IsUnique();
        });

        // Review configuration
        modelBuilder.Entity<Review>(e =>
        {
            e.HasOne(x => x.User)
             .WithMany()
             .HasForeignKey(x => x.AppUserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product)
             .WithMany()
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.AppUserId, x.ProductId }).IsUnique();
            e.Property(x => x.Rating);
        });
    }
}