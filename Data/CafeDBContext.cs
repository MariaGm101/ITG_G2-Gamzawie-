using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using cafe_Shop_project.Models;
namespace cafe_Shop_project.Data
{
    public class CafeDBContext:IdentityDbContext<User>
    {
        public CafeDBContext(DbContextOptions<CafeDBContext> options): base(options)
        {

        }
        public DbSet<Product> products { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Orders> orders { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Cart> carts { get; set; }
    }
}
