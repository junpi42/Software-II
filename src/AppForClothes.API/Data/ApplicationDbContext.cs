using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
namespace AppForClothes.API.Data
{


    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
               : base(options)
        {

        }
        // DbSet for Restock

        public DbSet<ProductSupplied> ProductSupplied { get; set; }
        public DbSet<RestockProduct> RestockProduct { get; set; }
        public DbSet<Restock> Restock { get; set; }
        public DbSet<Supplier> Supplier { get; set; }
        public DbSet<Brand> Brand { get; set; }

        //End DbSet for Restock

        // Common DbSet
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Product> Products { get; set; }
        //End Common DbSet

        public DbSet<Membership> Memberships { get; set; }
        public DbSet<MembershipCustomer> MembershipCustomers { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<TypeofClothes> TypeofClothes { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ProductSupplied>().HasKey(pi => new { pi.SupplierId, pi.ProductId });
            builder.Entity<RestockProduct>().HasKey(pi => new { pi.ProductSuppliedId, pi.RestockId });

        }
    }
}