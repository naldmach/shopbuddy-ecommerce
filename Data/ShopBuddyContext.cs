using Microsoft.EntityFrameworkCore;
using ShopBuddy.Models;

namespace ShopBuddy.Data
{
    public class ShopBuddyContext : DbContext
    {
        public ShopBuddyContext(DbContextOptions<ShopBuddyContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Wireless Bluetooth Headphones",
                    Description = "High-quality wireless headphones with noise cancellation",
                    Price = 99.99m,
                    Stock = 50,
                    Category = "Electronics",
                    ImageUrl = "/images/headphones.jpg",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Smart Fitness Watch",
                    Description = "Track your fitness goals with this advanced smartwatch",
                    Price = 199.99m,
                    Stock = 30,
                    Category = "Electronics",
                    ImageUrl = "/images/smartwatch.jpg",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 3,
                    Name = "Organic Cotton T-Shirt",
                    Description = "Comfortable and eco-friendly cotton t-shirt",
                    Price = 29.99m,
                    Stock = 100,
                    Category = "Clothing",
                    ImageUrl = "/images/tshirt.jpg",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 4,
                    Name = "Stainless Steel Water Bottle",
                    Description = "Keep your drinks cold for hours with this insulated bottle",
                    Price = 24.99m,
                    Stock = 75,
                    Category = "Home & Garden",
                    ImageUrl = "/images/waterbottle.jpg",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}
