using AlFarida.BLL.Managers;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;

namespace AlFarida.BLL.Services;

public class LoggerService
{
    private readonly AlFaridaDbContext _ctx = new();

    public async Task LogAsync(string action, string? details = null)
    {
        _ctx.ActivityLogs.Add(new ActivityLog
        {
            EmployeeID = SessionManager.CurrentUser?.EmployeeID ?? 0,
            Action = action,
            Details = details,
            LogDate = DateTime.Now
        });
        await _ctx.SaveChangesAsync();
    }
}