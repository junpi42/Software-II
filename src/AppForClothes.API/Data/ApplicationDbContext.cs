using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
namespace AppForClothes.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
            public DbSet<Customer> Customers { get; set; }
            public DbSet<Membership> Memberships { get; set; }
            public DbSet<Promotion> Promotions { get; set; }
    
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
        }
    }
}