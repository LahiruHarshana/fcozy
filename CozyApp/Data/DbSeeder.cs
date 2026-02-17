using CozyComfortApp.Models;

namespace CozyComfortApp.Data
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
                    // Distributors
                    new User
                    {
                        FirstName = "Aura",
                        LastName = "Logistics",
                        Email = "auralogistichub@cozy.com",
                        Password = "Aura@2026",
                        Role = "Distributor"
                    },
                    new User
                    {
                        FirstName = "Nexus",
                        LastName = "SupplyChain",
                        Email = "nexussupplychain@cozy.com",
                        Password = "Nexus@2026",
                        Role = "Distributor"
                    },
                    new User
                    {
                        FirstName = "Velocity",
                        LastName = "Distribution",
                        Email = "velocitydistribution@cozy.com",
                        Password = "Velocity@2026",
                        Role = "Distributor"
                    },
                    // Seller
                    new User
                    {
                        FirstName = "John",
                        LastName = "Seller",
                        Email = "seller@cozy.com",
                        Password = "Seller@2026",
                        Role = "Seller"
                    }
                );
                context.SaveChanges();
                Console.WriteLine("✅ Users seeded successfully.");
            }

            // Seed Products (only if empty)
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product
                    {
                        Name = "Royal Cashmere Throw",
                        Price = 12500.00m,
                        ImageName = "blanket1.jpg",
                        StockQuantity = 25,
                        DistributorEmail = "auralogistichub@cozy.com"
                    },
                    new Product
                    {
                        Name = "Velvet Dream Blanket",
                        Price = 9800.00m,
                        ImageName = "blanket2.jpg",
                        StockQuantity = 30,
                        DistributorEmail = "auralogistichub@cozy.com"
                    },
                    new Product
                    {
                        Name = "Alpine Wool Comfort",
                        Price = 15000.00m,
                        ImageName = "blanket3.jpg",
                        StockQuantity = 18,
                        DistributorEmail = "nexussupplychain@cozy.com"
                    },
                    new Product
                    {
                        Name = "Silk Fusion Wrap",
                        Price = 18500.00m,
                        ImageName = "blanket4.jpg",
                        StockQuantity = 12,
                        DistributorEmail = "nexussupplychain@cozy.com"
                    },
                    new Product
                    {
                        Name = "Heritage Cotton Quilt",
                        Price = 7500.00m,
                        ImageName = "blanket5.jpg",
                        StockQuantity = 40,
                        DistributorEmail = "velocitydistribution@cozy.com"
                    },
                    new Product
                    {
                        Name = "Midnight Luxe Fleece",
                        Price = 11000.00m,
                        ImageName = "blanket6.jpg",
                        StockQuantity = 22,
                        DistributorEmail = "velocitydistribution@cozy.com"
                    }
                );
                context.SaveChanges();
                Console.WriteLine("✅ Products seeded successfully.");
            }
        }
    }
}
