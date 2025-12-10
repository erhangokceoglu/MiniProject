using MiniProject.DAL.Entities;
using MiniProject.DAL.Enums;
using System.Security.Cryptography;
using System.Text;
namespace MiniProject.DAL.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var users = new List<User>
            {
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "alice",
                    Email = "alice@example.com",
                    PasswordHash = HashPassword("password123"),
                    Role = Role.User,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "bob",
                    Email = "bob@example.com",
                    PasswordHash = HashPassword("password123"),
                    Role = Role.Instructor,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "carol",
                    Email = "carol@example.com",
                    PasswordHash = HashPassword("password123"),
                    Role = Role.Admin,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                }
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }

        if (!context.Courses.Any())
        {
            var courses = new List<Course>
            {
                new Course
                {
                    Id = Guid.NewGuid(),
                    Title = "C# Modern Practices",
                    Description = "C# 12 and .NET 8 ile modern uygulama geliştirme.",
                    Instructor = "bob",
                    Price = 49.99m,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new Course
                {
                    Id = Guid.NewGuid(),
                    Title = "Entity Framework Core - Practical",
                    Description = "EF Core ile veri erişim pratikleri.",
                    Instructor = "bob",
                    Price = 39.99m,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new Course
                {
                    Id = Guid.NewGuid(),
                    Title = "ASP.NET Core API Development",
                    Description = "RESTful API tasarımı ve uygulaması.",
                    Instructor = "bob",
                    Price = 59.99m,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                }
            };

            context.Courses.AddRange(courses);
            context.SaveChanges();
        }
    }

    public static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }

    public static bool VerifyPassword(string hash, string password) => string.Equals(hash, HashPassword(password), StringComparison.OrdinalIgnoreCase);
}