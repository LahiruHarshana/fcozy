namespace CozyService.Models
{
    public static class DbSeeder
    {
        public static void Seed(CozyDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed Users (only if empty)
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        Email = "admin@cozy.com",
                        Password = "Admin@2026",
                        Role = "Manufacturer"
                    }
                );
                context.SaveChanges();
                Console.WriteLine("✅ CozyService users seeded successfully.");
            }

            // Seed StockRequests sample (only if empty)
            if (!context.StockRequests.Any())
            {
                context.StockRequests.AddRange(
                    new StockRequest
                    {
                        ProductName = "Royal Cashmere Throw",
                        RequestedQuantity = 50,
                        DistributorName = "Aura Logistics Hub",
                        RequestDate = DateTime.Now,
                        Status = "Pending"
                    }
                );
                context.SaveChanges();
                Console.WriteLine("✅ CozyService stock requests seeded successfully.");
            }
        }
    }
}
