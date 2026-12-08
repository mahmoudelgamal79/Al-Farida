using AlFarida.Core.DTOs;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.BLL.Services;

public class InvoiceService
{
    private readonly AlFaridaDbContext _ctx = new();

    public async Task<InvoiceDTO?> GetInvoiceDTOAsync(int saleId)
    {
        var sale = await _ctx.Sales
            .Include(s => s.Items)
            .Include(s => s.Customer)
            .Include(s => s.Employee)
            .FirstOrDefaultAsync(s => s.SaleID == saleId);

        if (sale == null) return null;

        return new InvoiceDTO
        {
            InvoiceNumber = sale.InvoiceNumber,
            CustomerName = sale.Customer?.FullNameAr ?? "نقدي",
            CustomerPhone = sale.Customer?.PhoneNumber ?? "",
            SaleDate = sale.SaleDate,
            SubTotal = sale.SubTotal,
            Discount = sale.Discount,
            TotalAmount = sale.TotalAmount,
            PaidAmount = sale.PaidAmount,
            Remaining = sale.Remaining,
            PaymentMethod = sale.PaymentMethod.ToString(),
            CashierName = sale.Employee?.FullNameAr ?? "",
            Items = sale.Items.Select(i => new InvoiceItemDTO
            {
                NameAr = i.ProductNameAr,
                Barcode = i.Barcode,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Total = i.TotalPrice
            }).ToList()
        };
    }
}