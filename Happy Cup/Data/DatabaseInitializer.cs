using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;

namespace Happy_Cup.Data;

public static class DatabaseInitializer
{
    // Explicit CLI operation only; normal application startup never modifies the schema.
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CoffeeGoDbContext>();
        await db.Database.EnsureCreatedAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        foreach (var name in new[] { "ADMIN", "STAFF", "SHIPPER", "CUSTOMER" })
            if (!await db.Roles.AnyAsync(r => r.RoleName == name))
                db.Roles.Add(new Role { RoleName = name });
        await db.SaveChangesAsync();

        if (!await db.Products.AnyAsync())
        {
            var traditional = await db.Categories.FirstOrDefaultAsync(c => c.CategoryName == "Cà phê phin")
                ?? new Category { CategoryName = "Cà phê phin", IsActive = true };
            var espresso = await db.Categories.FirstOrDefaultAsync(c => c.CategoryName == "Espresso & Cà phê máy")
                ?? new Category { CategoryName = "Espresso & Cà phê máy", IsActive = true };
            foreach (var (name, price, category, description) in new[] {
                ("Phin sữa đá", 29000m, traditional, "Cà phê phin đậm đà, hòa cùng sữa đặc ngọt dịu."),
                ("Phin đen đá", 25000m, traditional, "Hương cà phê mộc mạc, đậm vị và đầy tỉnh táo."),
                ("Bạc xỉu", 32000m, traditional, "Một chút cà phê, nhiều hơn vị sữa béo thơm."),
                ("Cà phê muối", 35000m, traditional, "Lớp kem muối dịu nhẹ cân bằng vị cà phê."),
                ("Americano", 35000m, espresso, "Espresso pha cùng nước, thanh nhẹ và thơm nồng."),
                ("Caffè Latte", 39000m, espresso, "Espresso hòa cùng sữa, êm dịu trong từng ngụm."),
                ("Cappuccino", 39000m, espresso, "Cân bằng giữa espresso, sữa và lớp bọt mịn."),
                ("Espresso", 30000m, espresso, "Một tách nhỏ, hương vị cà phê trọn vẹn.") })
            {
                db.Products.Add(new Product {
                    ProductName = name, Category = category, Description = description,
                    ImageUrl = "/images/coffee-scene.svg", IsAvailable = true, CreatedAt = DateTime.UtcNow,
                    ProductVariants = new List<ProductVariant> {
                        new() { SizeCode = "S", Price = price, IsAvailable = true },
                        new() { SizeCode = "M", Price = price + 6000, IsAvailable = true },
                        new() { SizeCode = "L", Price = price + 12000, IsAvailable = true }
                    }
                });
            }
        }

        var email = config["Bootstrap:AdminEmail"]?.Trim().ToLowerInvariant();
        var password = config["Bootstrap:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(email) && !await db.Users.AnyAsync(u => u.Email == email))
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
                throw new InvalidOperationException("Bootstrap:AdminPassword phải có ít nhất 12 ký tự.");
            var role = await db.Roles.SingleAsync(r => r.RoleName == "ADMIN");
            var admin = new User { FullName = "Quản trị EZ Coffee", Email = email,
                RoleId = role.RoleId, IsActive = true, CreatedAt = DateTime.UtcNow };
            admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, password);
            db.Users.Add(admin);
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
