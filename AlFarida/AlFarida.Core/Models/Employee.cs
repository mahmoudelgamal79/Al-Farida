using AlFarida.Core.Enums;

namespace AlFarida.Core.Models;

public class Employee
{
    public int EmployeeID { get; set; }
    public string FullNameAr { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Cashier;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
