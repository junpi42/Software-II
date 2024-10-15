using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace AppForClothes.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<ProductSupplied> ProductSupplied { get; set; }
        public DbSet<Manager> Manager { get; set; }
        public DbSet<RestockProduct> RestockProduct { get; set; }
        public DbSet<Restock> Restock { get; set; }
        public DbSet<Supplier> Supplier { get; set; }
        public DbSet<Product> Product { get; set; }


        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<ProductSupplied>().HasKey(pi => new { pi.SupplierEmail, pi.ProductId });
            builder.Entity<RestockProduct>().HasKey(pi => new { pi.RestockId, pi.ProductSuppliedId });

        }
    }
}