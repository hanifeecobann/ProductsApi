using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebApiUygulama.Models
{
    public class ProductsContext :IdentityDbContext<Appuser,AppRole,int>
    {
        public ProductsContext(DbContextOptions<ProductsContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Elbise", Price = 500, IsActive = true },
                new Product { ProductId = 2, ProductName = "Ceket", Price = 200, IsActive = true },
                new Product { ProductId = 3, ProductName = "Ayakkabı", Price = 100, IsActive = true },
                new Product { ProductId = 4, ProductName = "Tshirt", Price = 50, IsActive = true },
                new Product { ProductId = 5, ProductName = "Kaban", Price = 900, IsActive = true });
        }

        internal async Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }

        public DbSet<Product> Products { get; set; }
    }
}
