using Ecommerse.App.Entities;
using Ecommerse.App.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerse.App
{
    public class EcommerseContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "EcommerseDb");
        }
    }
}
