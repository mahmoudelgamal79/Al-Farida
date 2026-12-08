using AlFarida.BLL.Services;
using AlFarida.Core.Enums;
using AlFarida.Core.Models;

namespace AlFarida.BLL.Managers;

public static class SessionManager
{
    public static Employee? CurrentUser { get; private set; }
    public static bool IsLoggedIn => CurrentUser != null;

    public static void Login(Employee emp) => CurrentUser = emp;
    public static void Logout() => CurrentUser = null;

    public static bool HasRole(UserRole role) =>
        CurrentUser?.Role == role || CurrentUser?.Role == UserRole.Admin;
}
