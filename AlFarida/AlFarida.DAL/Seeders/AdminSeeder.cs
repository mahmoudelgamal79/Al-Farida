using BCrypt.Net;
using AlFarida.Core.Enums;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;

namespace AlFarida.DAL.Seeders;

public static class AdminSeeder
{
    public static async Task SeedAsync(AlFaridaDbContext ctx)
    {
        if (!ctx.Employees.Any())
        {
            ctx.Employees.Add(new Employee
            {
                FullNameAr = "المدير العام",
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),

                Role = UserRole.Admin,
                IsActive = true
            });
            await ctx.SaveChangesAsync();
        }
    }
}