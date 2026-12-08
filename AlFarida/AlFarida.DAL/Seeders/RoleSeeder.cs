using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlFarida.Core.Enums;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Seeders
{
    /// <summary>
    /// Ensures default employee accounts exist for each non-Admin role.
    /// Idempotent — only inserts roles that don't yet have at least one active
    /// employee assigned.
    /// </summary>
    internal class RoleSeeder
    {
        public static async Task SeedAsync(AlFaridaDbContext ctx)
        {
            var existingRoles = await ctx.Employees.Select(e => e.Role).ToListAsync();
            if (!existingRoles.Contains(UserRole.Manager))
            {
                ctx.Employees.Add(new Core.Models.Employee
                {
                    FullNameAr = "مدير المخزن",
                    Username = "manager",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("manager123"),
                    Role = UserRole.Manager,
                    IsActive = true
                });
            }
            if (!existingRoles.Contains(UserRole.Cashier))
            {
                ctx.Employees.Add(new Core.Models.Employee
                {
                    FullNameAr = "كاشير 1",
                    Username = "cashier",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("cashier123"),
                    Role = UserRole.Cashier,
                    IsActive = true
                });
            }
            await ctx.SaveChangesAsync();
        }
    }
}
