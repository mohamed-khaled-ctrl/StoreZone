using StoreZone.Models;

namespace StoreZone.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // Configure Decimal Precision
            // =========================
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // =========================
            // Seed Categories
            // =========================
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Electronics"
                },
                new Category
                {
                    Id = 2,
                    Name = "Laptops"
                },
                new Category
                {
                    Id = 3,
                    Name = "Accessories"
                },
                new Category
                {
                    Id = 4,
                    Name = "Gaming"
                }
            );

            // =========================
            // Seed Products
            // =========================
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "iPhone 15",
                    Price = 1200,
                    Description = "Apple smartphone",
                    ImageUrl = "iphone.jpg",
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Dell XPS",
                    Price = 2000,
                    Description = "Dell Laptop",
                    ImageUrl = "dell.jpg",
                    CategoryId = 2
                },
                new Product
                {
                    Id = 3,
                    Name = "Gaming Headset",
                    Price = 150,
                    Description = "RGB Headset",
                    ImageUrl = "headset.jpg",
                    CategoryId = 3
                }
            );
        }
    }
}