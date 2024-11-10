using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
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


        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<MembershipCustomer> MembershipCustomers { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure one-to-many relationship between Promotion and Membership
            builder.Entity<Promotion>()
                .HasMany(p => p.Memberships)
                .WithOne(m => m.Promotion)
                .HasForeignKey(m => m.PromotionId);

            builder.Entity<ProductSupplied>().HasKey(pi => new { pi.SupplierEmail, pi.ProductId });
            builder.Entity<RestockProduct>().HasKey(pi => new { pi.RestockId, pi.ProductSuppliedId });

            builder.Entity<Cart>()
              .HasMany(p => p.BoughtClothes)
              .WithOne(ci => ci.Cart)
              .HasForeignKey(ci => ci.CartId);
        }
    }
}