using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Core.Enums;
using OrderManagementApp.Security;

namespace OrderManagementApp.Data
{
    /// <summary>
    /// Seeds initial data on application startup (Development only):
    /// 1. an admin user, using credentials from configuration (User Secrets)
    /// 2. sample products with stock, so customers can place orders right away
    /// Each part runs only if the data does not already exist, so it is safe to run on every startup.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OrderManagementAppDbContext>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<OrderManagementAppDbContext>>();

            await SeedAdminAsync(context, config, logger);
            await SeedProductsAsync(context, logger);
        }

        /// <summary>
        /// Creates the admin user if no admin exists.
        /// Credentials are read from the "SeedAdmin" configuration section, never hard-coded.
        /// </summary>
        private static async Task SeedAdminAsync(
            OrderManagementAppDbContext context, IConfiguration config, ILogger logger)
        {
            if (await context.Users.AnyAsync(u => u.UserRole == UserRole.Admin))
                return;

            var section = config.GetSection("SeedAdmin");
            var username = section["Username"];
            var email = section["Email"];
            var password = section["Password"];

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "No admin user exists and SeedAdmin credentials are not configured. " +
                    "Set SeedAdmin:Username, SeedAdmin:Email and SeedAdmin:Password in User Secrets.");
                return;
            }

            // a user with the same username or email may already exist with another role
            // (e.g. registered as a customer); don't crash on the unique index, just warn
            if (await context.Users.AnyAsync(u => u.Username == username || u.Email == email))
            {
                logger.LogWarning(
                    "Cannot seed admin: a user with username '{Username}' or email '{Email}' already exists. " +
                    "Choose different SeedAdmin credentials or change that user's role to Admin.",
                    username, email);
                return;
            }

            context.Users.Add(new User
            {
                Username = username,
                Email = email,
                Password = EncryptionUtil.Encrypt(password),
                Firstname = section["Firstname"] ?? "Admin",
                Lastname = section["Lastname"] ?? "User",
                UserRole = UserRole.Admin
            });

            await context.SaveChangesAsync();
            logger.LogInformation("Seeded admin user '{Username}'", username);
        }

        /// <summary>
        /// Adds sample products with stock if the product table is empty.
        /// </summary>
        private static async Task SeedProductsAsync(OrderManagementAppDbContext context, ILogger logger)
        {
            if (await context.Products.AnyAsync())
                return;

            var samples = new (string Description, decimal Price, int Stock)[]
            {
                ("Laptop 15.6\"",        749.00m,  15),
                ("Wireless Mouse",        19.90m, 120),
                ("Mechanical Keyboard",   89.00m,  40),
                ("27\" Monitor",         229.00m,  25),
                ("USB-C Hub",             34.50m,  60),
                ("Noise-Cancelling Headphones", 149.00m, 30),
                ("External SSD 1TB",      99.90m,  45),
                ("Webcam Full HD",        49.00m,  50)
            };

            foreach (var (description, price, stock) in samples)
            {
                var product = new Product { Description = description, Price = price };
                context.Products.Add(product);
                context.Inventories.Add(new Inventory { Product = product, Stock = stock });
            }

            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} sample products with stock", samples.Length);
        }
    }
}
