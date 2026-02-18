using Microsoft.EntityFrameworkCore;

namespace CozyService.Models 
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

   public class CozyDbContext : DbContext
    {
        public CozyDbContext(DbContextOptions<CozyDbContext> options) : base(options) { }

        
        public DbSet<User> Users { get; set; } 
        public DbSet<Product> Products { get; set; }
        public DbSet<StockRequest> StockRequests { get; set; }
    }
}