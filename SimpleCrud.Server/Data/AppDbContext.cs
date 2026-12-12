using Microsoft.EntityFrameworkCore;
using SimpleCrud.Server.Models;

namespace SimpleCrud.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Product
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);
        
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .Property(p => p.Name)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Product>()
            .Property(p => p.Description)
            .HasMaxLength(1000);
        
        // Category 
        modelBuilder.Entity<Category>()
            .Property(c => c.Name)
            .HasMaxLength(100);
        
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();
    }
}