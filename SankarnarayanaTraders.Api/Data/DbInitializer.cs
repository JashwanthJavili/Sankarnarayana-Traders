using Microsoft.AspNetCore.Identity;
using SankarnarayanaTraders.Api.Models;

namespace SankarnarayanaTraders.Api.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Ensure the database is created
            context.Database.EnsureCreated();

            // Create roles
            string[] roleNames = { "ShopOwner", "Agent" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(roleName));
                }
            }

            // Seed Shop Owner 1
            var owner1 = new ApplicationUser
            {
                UserName = "sankarnarayan",
                Email = "sankarnarayana@gmail.com",
                Name = "SankarNarayan",
                Phone = "+919160125245"
            };
            if (await userManager.FindByNameAsync(owner1.UserName) == null)
            {
                var result = await userManager.CreateAsync(owner1, "Owner@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(owner1, "ShopOwner");
                }
            }

            // Seed Shop Owner 2
            var owner2 = new ApplicationUser
            {
                UserName = "bujamharish",
                Email = "bujamharish@gmail.com",
                Name = "Bujam Harish",
                Phone = "+919160125245"
            };
            if (await userManager.FindByNameAsync(owner2.UserName) == null)
            {
                var result = await userManager.CreateAsync(owner2, "Owner@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(owner2, "ShopOwner");
                }
            }

            // Seed Agent 1
            var agent1 = new ApplicationUser
            {
                UserName = "jane.smith@gmail.com",
                Email = "jane.smith@gmail.com",
                Name = "Jane Smith",
                Phone = "9876543210"
            };
            if (await userManager.FindByNameAsync(agent1.UserName) == null)
            {
                var result = await userManager.CreateAsync(agent1, "Agent@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(agent1, "Agent");
                }
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Grains & Pulses" },
                    new Category { Name = "Spices & Masalas" },
                    new Category { Name = "Oils" },
                    new Category { Name = "Dry Fruits & Nuts" },
                    new Category { Name = "Miscellaneous Grocery" }
                );
                await context.SaveChangesAsync();
            }

            // Seed Items
            if (!context.Items.Any())
            {
                var grains = context.Categories.First(c => c.Name == "Grains & Pulses");
                var spices = context.Categories.First(c => c.Name == "Spices & Masalas");
                var oils = context.Categories.First(c => c.Name == "Oils");
                var dryFruits = context.Categories.First(c => c.Name == "Dry Fruits & Nuts");
                var misc = context.Categories.First(c => c.Name == "Miscellaneous Grocery");

                context.Items.AddRange(
                    // Grains & Pulses
                    new Item { CategoryId = grains.Id, ItemName = "Sona Masoori Rice", Price = 60.00m, QuantityInStock = 500 },
                    new Item { CategoryId = grains.Id, ItemName = "Chana Dal", Price = 90.00m, QuantityInStock = 300 },
                    new Item { CategoryId = grains.Id, ItemName = "Toor Dal", Price = 110.00m, QuantityInStock = 200 },
                    // Spices & Masalas
                    new Item { CategoryId = spices.Id, ItemName = "Red Chilli", Price = 150.00m, QuantityInStock = 100 },
                    new Item { CategoryId = spices.Id, ItemName = "Turmeric", Price = 120.00m, QuantityInStock = 150 },
                    new Item { CategoryId = spices.Id, ItemName = "Coriander Seeds", Price = 80.00m, QuantityInStock = 200 },
                    // Oils
                    new Item { CategoryId = oils.Id, ItemName = "Sunflower Oil", Price = 180.00m, QuantityInStock = 50 },
                    new Item { CategoryId = oils.Id, ItemName = "Groundnut Oil", Price = 200.00m, QuantityInStock = 40 },
                    new Item { CategoryId = oils.Id, ItemName = "Coconut Oil", Price = 220.00m, QuantityInStock = 30 },
                    // Dry Fruits & Nuts
                    new Item { CategoryId = dryFruits.Id, ItemName = "Cashews", Price = 600.00m, QuantityInStock = 20 },
                    new Item { CategoryId = dryFruits.Id, ItemName = "Almonds", Price = 700.00m, QuantityInStock = 15 },
                    new Item { CategoryId = dryFruits.Id, ItemName = "Raisins", Price = 300.00m, QuantityInStock = 50 },
                    // Miscellaneous Grocery
                    new Item { CategoryId = misc.Id, ItemName = "Salt", Price = 20.00m, QuantityInStock = 1000 },
                    new Item { CategoryId = misc.Id, ItemName = "Tamarind", Price = 150.00m, QuantityInStock = 80 },
                    new Item { CategoryId = misc.Id, ItemName = "Poha", Price = 40.00m, QuantityInStock = 200 }
                );
                await context.SaveChangesAsync();
            }

            // Seed a Customer
            if (!context.Customers.Any())
            {
                context.Customers.Add(new Customer
                {
                    Name = "John Doe",
                    Phone = "555-1234",
                    Address = "123 Main St"
                });
                await context.SaveChangesAsync();
            }

            // Seed an Order for Agent 1
            var agentUser = await userManager.FindByNameAsync(agent1.UserName);
            if (!context.Orders.Any() && agentUser != null)
            {
                context.Orders.Add(new Order
                {
                    AgentId = agentUser.Id,
                    CustomerId = 1,
                    OrderDate = DateTime.Now,
                    TotalAmount = 150.00m,
                    Status = "Pending"
                });
                await context.SaveChangesAsync();
            }
        }
    }
}