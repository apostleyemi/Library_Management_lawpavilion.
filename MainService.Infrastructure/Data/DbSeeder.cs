using System;
using MainService.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using MainService.Infrastructure.Data;

namespace MainService.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var added = false;

            if (!context.Books.Any())
            {
                context.Books.AddRange(new[]
                {
                    new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", ISBN = "9780201616224", PublishedDate = new DateTime(1999,10,20) },
                    new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", PublishedDate = new DateTime(2008,8,1) },
                    new Book { Title = "Design Patterns", Author = "Erich Gamma", ISBN = "9780201633610", PublishedDate = new DateTime(1994,10,31) },
                    new Book { Title = "Refactoring", Author = "Martin Fowler", ISBN = "9780201485677", PublishedDate = new DateTime(1999,7,8) },
                    new Book { Title = "Domain-Driven Design", Author = "Eric Evans", ISBN = "9780321125217", PublishedDate = new DateTime(2003,8,30) },
                    new Book { Title = "Working Effectively with Legacy Code", Author = "Michael Feathers", ISBN = "9780131177055", PublishedDate = new DateTime(2004,9,30) }
                });
                added = true;
            }

            if (added)
            {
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
            IdentityUser admin = await userManager.FindByNameAsync("admin");
            if (admin == null)
            {
                admin = new IdentityUser { UserName = "admin", Email = "admin@example.com", EmailConfirmed = true };
                await userManager.CreateAsync(admin, "password123");
            }

            IdentityUser user = await userManager.FindByNameAsync("user");
            if (user == null)
            {
                user = new IdentityUser { UserName = "user", Email = "user@example.com", EmailConfirmed = true };
                await userManager.CreateAsync(user, "userpass");
            }

            // Assign roles
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (!await userManager.IsInRoleAsync(user, "User"))
            {
                await userManager.AddToRoleAsync(user, "User");
            }

            // Add sample claims to admin
            var adminClaims = await userManager.GetClaimsAsync(admin);
            if (!adminClaims.Any(c => c.Type == ClaimTypes.Role && c.Value == "Admin"))
            {
                await userManager.AddClaimAsync(admin, new Claim(ClaimTypes.Role, "Admin"));
            }
        }
    }
}
