using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineShops.Models;

namespace OnlineShops.Data
{
    public class ShopData:IdentityDbContext<Users,IdentityRole<int>,int>
    {
        
        public ShopData():base() { }
        public ShopData(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Users> users { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Images> images { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }

    }
}
