using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Infrastructure.Persistence;


// App pehli baar chale to pehla Admin user aur kuch sample classes bana deta hai.

public static class DbInitializer
{
    public static async Task SeedAsync(SchoolDbContext context, IPasswordHasher hasher)
    {
        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new AppUser
            {
                Email = "admin@school.com",
                PasswordHash = hasher.Hash("Admin@123"),
                Role = "Admin",
                IsActive = true
            });
        }

        if (!await context.Classes.AnyAsync())
        {
            context.Classes.AddRange(
                new SchoolClass { Name = "Class 1", Description = "Grade 1" },
                new SchoolClass { Name = "Class 2", Description = "Grade 2" },
                new SchoolClass { Name = "Class 3", Description = "Grade 3" });
        }

        await context.SaveChangesAsync();
    }
}
