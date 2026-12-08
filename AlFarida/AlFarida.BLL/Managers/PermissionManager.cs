using AlFarida.Core.Enums;

namespace AlFarida.BLL.Managers;

public static class PermissionManager
{
    public static bool CanAccessSales() => SessionManager.IsLoggedIn;
    public static bool CanAddProduct() => SessionManager.HasRole(UserRole.Manager);
    public static bool CanDeleteProduct() => SessionManager.HasRole(UserRole.Admin);
    public static bool CanViewReports() => SessionManager.HasRole(UserRole.Manager);
    public static bool CanManageUsers() => SessionManager.HasRole(UserRole.Admin);
    public static bool CanManageSettings() => SessionManager.HasRole(UserRole.Admin);
}