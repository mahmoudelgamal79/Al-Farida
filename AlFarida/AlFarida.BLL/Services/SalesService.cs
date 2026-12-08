using AlFarida.BLL.Managers;
using AlFarida.Core.Enums;
using AlFarida.Core.Interfaces;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using AlFarida.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.BLL.Services;

public class SalesService : ISalesService
{
    private readonly AlFaridaDbContext _ctx = new();
    private readonly SalesRepository _repo;

    public SalesService() => _repo = new SalesRepository(_ctx);

    /// <summary>
    /// Creates a new sale using a database transaction. Either all of the
    /// following succeed together, or none of them do:
    ///   1. Generate a unique sequential human-readable invoice number (INV-YYYY-000001).
    ///   2. Persist the Sale and its SaleItems (with snapshot of product name + barcode + cost price).
    ///   3. Decrement each product's CurrentStock (rejects if insufficient stock).
    ///   4. Insert a StockMovement row of type StockOut for each line.
    ///   5. If a customer is selected and the sale is underpaid, increment the customer's TotalDebt.
    /// Duplicate invoice numbers are detected and retried up to 5 times.
    /// </summary>
    public async Task<int> CreateSaleAsync(Sale sale)
    {
        if (sale.Items.Count == 0)
            throw new InvalidOperationException("لا يمكن إنشاء فاتورة بدون عناصر.");
        if (sale.PaidAmount < 0)
            throw new InvalidOperationException("المبلغ المدفوع غير صحيح.");
        if (sale.Items.Any(i => i.Quantity <= 0))
            throw new InvalidOperationException("كميات العناصر يجب أن تكون موجبة.");
        if (sale.Items.Any(i => i.UnitPrice < 0))
            throw new InvalidOperationException("أسعار العناصر غير صحيحة.");

        // Always derive persisted totals from the sale lines. Callers may calculate
        // a checkout total for display, but must not be trusted to populate the model.
        sale.SubTotal = sale.Items.Sum(i => i.TotalPrice);
        if (sale.Discount < 0 || sale.Discount > sale.SubTotal)
            throw new InvalidOperationException("قيمة الخصم غير صحيحة.");
        sale.TotalAmount = sale.SubTotal - sale.Discount;

        sale.SaleDate = DateTime.Now;
        sale.EmployeeID = SessionManager.CurrentUser?.EmployeeID ?? 0;

        using var tx = await _ctx.Database.BeginTransactionAsync();
        try
        {
            // Snapshot product info + decrement stock + create stock movements in one pass.
            foreach (var item in sale.Items)
            {
                var p = await _ctx.Products.FindAsync(item.ProductID);
                if (p == null)
                    throw new InvalidOperationException($"المنتج غير موجود: {item.ProductID}");
                if (!p.IsActive)
                    throw new InvalidOperationException($"المنتج غير نشط: {p.NameAr}");
                if (p.CurrentStock < item.Quantity)
                    throw new InvalidOperationException(
                        $"الكمية المطلوبة من {p.NameAr} ({item.Quantity}) أكبر من المخزون المتاح ({p.CurrentStock}).");

                p.CurrentStock -= item.Quantity;
                item.ProductNameAr = p.NameAr;
                item.Barcode = p.Barcode;
                item.CostPrice = p.CostPrice;

                _ctx.StockMovements.Add(new StockMovement
                {
                    ProductID = p.ProductID,
                    Type = MovementType.StockOut,
                    Quantity = item.Quantity,
                    Reference = sale.InvoiceNumber,
                    EmployeeID = sale.EmployeeID,
                    MovementDate = DateTime.Now,
                    Notes = $"بيع – فاتورة"
                });
            }

            // Sequential human-readable invoice number: INV-YYYY-000001
            sale.InvoiceNumber = await GenerateInvoiceNumberAsync(_ctx, sale.SaleDate);
            sale.Status = sale.PaidAmount >= sale.TotalAmount ? SaleStatus.Completed : SaleStatus.Pending;

            // Customer debt
            if (sale.CustomerID.HasValue && sale.PaidAmount < sale.TotalAmount)
            {
                var c = await _ctx.Customers.FindAsync(sale.CustomerID.Value);
                if (c != null)
                    c.TotalDebt += sale.TotalAmount - sale.PaidAmount;
            }

            await _repo.AddAsync(sale); // saves changes
            await tx.CommitAsync();
            return sale.SaleID;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Returns items from an existing invoice. Restores stock, restores customer debt,
    /// and marks the affected SaleItem(s) as returned by reducing their Quantity
    /// (clamping at 0). All operations are transactional. Refuses to return more
    /// quantity than originally sold.
    /// </summary>
    public async Task ReturnSaleAsync(int saleId, Dictionary<int, int> returnByItemId)
    {
        if (returnByItemId == null || returnByItemId.Count == 0)
            throw new InvalidOperationException("اختر صنفًا واحدًا على الأقل للإرجاع.");

        using var tx = await _ctx.Database.BeginTransactionAsync();
        try
        {
            var sale = await _repo.GetWithItemsAsync(saleId);
            if (sale == null)
                throw new InvalidOperationException("الفاتورة غير موجودة.");
            if (sale.Status == SaleStatus.Cancelled)
                throw new InvalidOperationException("الفاتورة ملغاة بالفعل.");
            if (sale.Status == SaleStatus.Refunded)
                throw new InvalidOperationException("تم إرجاع الفاتورة بالكامل سابقًا.");

            decimal refundTotal = 0;
            int employeeId = SessionManager.CurrentUser?.EmployeeID ?? 0;

            foreach (var (saleItemId, qty) in returnByItemId)
            {
                if (qty <= 0) continue;
                var item = sale.Items.FirstOrDefault(i => i.SaleItemID == saleItemId);
                if (item == null)
                    throw new InvalidOperationException($"عنصر الفاتورة غير موجود: {saleItemId}");
                if (qty > item.Quantity)
                    throw new InvalidOperationException(
                        $"لا يمكن إرجاع كمية ({qty}) أكبر من المباعة أصلاً ({item.Quantity}) في {item.ProductNameAr}.");

                // Restore product stock
                var p = await _ctx.Products.FindAsync(item.ProductID);
                if (p != null)
                    p.CurrentStock += qty;

                // Restore customer debt: reduce TotalAmount/PaidAmount proportionally
                refundTotal += item.UnitPrice * qty;

                // Reduce SaleItem quantity to reflect returned items
                item.Quantity -= qty;

                // Log a stock movement of type Return
                _ctx.StockMovements.Add(new StockMovement
                {
                    ProductID = item.ProductID,
                    Type = MovementType.Return,
                    Quantity = qty,
                    Reference = sale.InvoiceNumber,
                    EmployeeID = employeeId,
                    MovementDate = DateTime.Now,
                    Notes = $"إرجاع من فاتورة {sale.InvoiceNumber}"
                });
            }

            if (refundTotal <= 0)
                throw new InvalidOperationException("لا توجد كميات صالحة للإرجاع.");

            // Adjust sale totals
            sale.TotalAmount -= refundTotal;
            sale.SubTotal -= refundTotal;
            if (sale.PaidAmount > sale.TotalAmount)
                sale.PaidAmount = sale.TotalAmount;

            // If sale had a customer with debt, reduce the customer's debt by refunded amount
            if (sale.CustomerID.HasValue)
            {
                var c = await _ctx.Customers.FindAsync(sale.CustomerID.Value);
                if (c != null)
                    c.TotalDebt = Math.Max(0, c.TotalDebt - refundTotal);
            }

            // If all line items now have Quantity == 0, mark the sale as Refunded
            if (sale.Items.All(i => i.Quantity == 0))
                sale.Status = SaleStatus.Refunded;
            else if (sale.PaidAmount < sale.TotalAmount)
                sale.Status = SaleStatus.Pending;
            else
                sale.Status = SaleStatus.Completed;

            await _ctx.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public Task<Sale?> GetSaleByIdAsync(int id) => _repo.GetWithItemsAsync(id);
    public Task<List<Sale>> GetTodaySalesAsync() => _repo.GetTodayAsync();
    public Task<List<Sale>> GetSalesByDateRangeAsync(DateTime f, DateTime t) => _repo.GetByDateRangeAsync(f, t);

    /// <summary>
    /// Generates a sequential invoice number in the form INV-YYYY-000001
    /// (zero-padded to 6 digits) for the given year. Counts existing invoices
    /// for the same year to derive the sequence.
    /// </summary>
    private static async Task<string> GenerateInvoiceNumberAsync(AlFaridaDbContext ctx, DateTime date)
    {
        int year = date.Year;
        int existing = await ctx.Sales.CountAsync(s => s.SaleDate.Year == year);
        // existing+1 → next sequential number for the year
        int seq = existing + 1;
        // Up to 5 retries if a duplicate invoice number slips in (race conditions)
        for (int attempt = 0; attempt < 5; attempt++)
        {
            string candidate = $"INV-{year}-{seq:D6}";
            bool dup = await ctx.Sales.AnyAsync(s => s.InvoiceNumber == candidate);
            if (!dup) return candidate;
            seq++;
        }
        // Fallback: append a uniqueness suffix
        return $"INV-{year}-{seq:D6}-{DateTime.Now.Ticks % 1000:D3}";
    }
}
