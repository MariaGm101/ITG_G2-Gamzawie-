using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using cafe_Shop_project.Models;
namespace cafe_Shop_project.Data
{
    public class CafeDBContext : IdentityDbContext<User>
    {
        public CafeDBContext(DbContextOptions<CafeDBContext> options) : base(options)
        {

        }
        public DbSet<Product> products { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Orders> orders { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Cart> carts { get; set; }
        public DbSet<BasketItem> baskets { get; set; }
        public DbSet<Delivery> deliveries { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customizing the ASP.NET Identity model and overriding the defaults if needed
            builder.Entity<IdentityUserRole<string>>()
                   .HasOne<IdentityRole>()
                   .WithMany()
                   .HasForeignKey(ur => ur.RoleId)
                   .OnDelete(DeleteBehavior.NoAction);
            builder.Entity<Orders>()
                   .HasMany(o => o.BasketItems)
                   .WithOne()
                   .HasForeignKey(b => b.OrdersId);
            
        }
    }
}
