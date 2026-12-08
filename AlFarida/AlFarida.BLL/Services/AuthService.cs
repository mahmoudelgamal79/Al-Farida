using AlFarida.BLL.Managers;
using AlFarida.Core.Interfaces;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.BLL.Services;

public class AuthService : IAuthService
{
    private readonly AlFaridaDbContext _ctx = new();

    public async Task<Employee?> LoginAsync(string username, string password)
    {
        var user = await _ctx.Employees
            .FirstOrDefaultAsync(e => e.Username == username && e.IsActive);
        if (user == null) return null;
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;
        SessionManager.Login(user);
        return user;
    }

    public string HashPassword(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password);
}