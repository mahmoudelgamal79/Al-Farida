using AlFarida.BLL.Managers;
using AlFarida.Core.Enums;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;

namespace AlFarida.BLL.Services;

public class InventoryService
{
    private readonly AlFaridaDbContext _ctx = new();

    public async Task AdjustStockAsync(int productId, int newQty, string notes)
    {
        var p = await _ctx.Products.FindAsync(productId);
        if (p == null) return;

        int diff = newQty - p.CurrentStock;
        p.CurrentStock = newQty;

        _ctx.StockMovements.Add(new StockMovement
        {
            ProductID = productId,
            Type = diff >= 0 ? MovementType.Adjustment : MovementType.StockOut,
            Quantity = Math.Abs(diff),
            EmployeeID = SessionManager.CurrentUser?.EmployeeID ?? 0,
            Notes = notes,
            MovementDate = DateTime.Now
        });
        await _ctx.SaveChangesAsync();
    }
}