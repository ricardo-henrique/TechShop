using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.Entities;
using TechShopApi.Enums;

namespace TechShopApi.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserEntity>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        // 1. Apply any pending migrations automatically
        await context.Database.MigrateAsync();

        // 2. Seed initial Admin user if none exists
        //var adminSection = configuration.GetSection("DefaultAdmin");
        //var adminEmail = adminSection["Email"] ?? "admin@techshop.com";

        //var adminExists = await context.Users.AnyAsync(u => u.Role == UserRole.Admin);
        //if (!adminExists)
        //{
        //    var admin = new UserEntity
        //    {
        //        Name = adminSection["Name"] ?? "TechShop Admin",
        //        Email = adminEmail,
        //        Age = int.Parse(adminSection["Age"] ?? "30"),
        //        Cpf = adminSection["Cpf"] ?? "00000000000",
        //        Role = UserRole.Admin,
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    var rawPassword = adminSection["Password"] ?? "Admin@123456";
        //    admin.Password = passwordHasher.HashPassword(admin, rawPassword);

        //    await context.Users.AddAsync(admin);
        //    await context.SaveChangesAsync();
        //}

        //// 3. Optional: Seed starter categories if the table is empty
        //if (!await context.Categories.AnyAsync())
        //{
        //    var starterCategories = new List<CategoryEntity>
        //    {
        //        new() { Name = "Notebooks", Description = "Laptops and ultrabooks", CreatedAt = DateTime.UtcNow },
        //        new() { Name = "Peripherals", Description = "Keyboards, mice, and headsets", CreatedAt = DateTime.UtcNow },
        //        new() { Name = "Monitors", Description = "Gaming and productivity displays", CreatedAt = DateTime.UtcNow }
        //    };

        //    await context.Categories.AddRangeAsync(starterCategories);
        //    await context.SaveChangesAsync();
        //}
    }
}
