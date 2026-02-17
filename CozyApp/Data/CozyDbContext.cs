using Microsoft.EntityFrameworkCore;
using CozyComfortApp.Models;

namespace CozyComfortApp.Data
{
    public class CozyDbContext : DbContext
    {
        public CozyDbContext(DbContextOptions<CozyDbContext> options) : base(options) { }

        // for users
        public DbSet<User> Users { get; set; }
        
        // for order
        public DbSet<Order> Orders { get; set; }

        // for prduct
        public DbSet<Product> Products { get; set; }
        
        public DbSet<FactoryRequest> FactoryRequests { get; set; }
    }
}