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
            public DbSet<Customer> Customers { get; set; }
            public DbSet<Membership> Memberships { get; set; }
            public DbSet<Promotion> Promotions { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<Cart> Carts { get; set; }
            public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MembershipPromotion>()
                .HasKey(mp => new { mp.MembershipId, mp.PromotionId }); 

            builder.Entity<MembershipPromotion>()
                .HasOne(mp => mp.Membership)
                .WithMany(m => m.MembershipPromotions)
                .HasForeignKey(mp => mp.MembershipId);

            builder.Entity<MembershipPromotion>()
                .HasOne(mp => mp.Promotion)
                .WithMany(p => p.MembershipPromotions)
                .HasForeignKey(mp => mp.PromotionId);

            builder.Entity<Customer>()
            .HasOne(c => c.Membership)
            .WithOne(m => m.Customer)
            .HasForeignKey<Membership>(m => m.CustomerId);

            builder.Entity<MembershipPromotion>()
                .HasKey(mp => new { mp.MembershipId, mp.PromotionId }); 

            builder.Entity<MembershipPromotion>()
                .HasOne(mp => mp.Membership)
                .WithMany(m => m.MembershipPromotions)
                .HasForeignKey(mp => mp.MembershipId);

            builder.Entity<MembershipPromotion>()
                .HasOne(mp => mp.Promotion)
                .WithMany(p => p.MembershipPromotions)
                .HasForeignKey(mp => mp.PromotionId);
            builder.Entity<Promotion>()
            .HasMany(p => p.Product)
            .WithMany(p => p.Promotions)
            .UsingEntity(j => j.ToTable("PromotionProducts"));


            builder.Entity<ProductSupplied>().HasKey(pi => new { pi.SupplierEmail, pi.ProductId });
            builder.Entity<RestockProduct>().HasKey(pi => new { pi.RestockId, pi.ProductSuppliedId });

            builder.Entity<Cart>()
              .HasMany(p => p.BoughtClothes)
              .WithOne(ci => ci.Cart)
              .HasForeignKey(ci => ci.CartId);
        }
    }
}