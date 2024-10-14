using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace AppForClothes.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Cart>()
              .HasMany(c => c.CartItems)
              .WithOne(ci => ci.Cart)
              .HasForeignKey(ci => ci.CartId);

            
           // builder.Entity<CartItem>()
                //.HasOne(ci => ci.Product)
               // .WithMany() 
               // .HasForeignKey(ci => ci.ProductId);
        }
    }
}