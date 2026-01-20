using MainService.Models;
using Microsoft.AspNetCore.Identity;

namespace MainService.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!context.Books.Any())
            {
                context.Books.AddRange(new[]
                {
                    new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "9780201616224", PublishedDate = new DateTime(1999,10,20) },
                    new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", PublishedDate = new DateTime(2008,8,1) },
                    new Book { Title = "Design Patterns", Author = "Erich Gamma", ISBN = "9780201633610", PublishedDate = new DateTime(1994,10,31) },
                });
                await context.SaveChangesAsync();
            }

            // Create roles if they do not exist
            var roles = new[] { "Admin", "User" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create Identity users and assign roles
            var admin = await userManager.FindByNameAsync("admin");
            if (admin == null)
            {
                admin = new IdentityUser { UserName = "admin", Email = "admin@example.com", EmailConfirmed = true };
                await userManager.CreateAsync(admin, "password123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            var user = await userManager.FindByNameAsync("user");
            if (user == null)
            {
                user = new IdentityUser { UserName = "user", Email = "user@example.com", EmailConfirmed = true };
                await userManager.CreateAsync(user, "userpass");
                await userManager.AddToRoleAsync(user, "User");
            }
        }
    }
}
