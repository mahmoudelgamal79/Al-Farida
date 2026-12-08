using System;
using System.Drawing;
using System.Windows.Forms;
using AlFarida.Core.DTOs;

namespace AlFarida.BLL.Helpers;

/// <summary>
/// Prints a simple thermal-style invoice using PrintDocument.
/// </summary>
public static class PrinterHelper
{
    /// <summary>
    /// Prints the given invoice to the default system printer.
    /// Uses a PrintDocument with a custom PrintPage handler that draws the
    /// invoice header, line items, and totals. Falls back to a preview
    /// MessageBox if the system has no printers installed.
    /// </summary>
    public static void PrintInvoice(InvoiceDTO invoice)
    {
        try
        {
            var doc = new System.Drawing.Printing.PrintDocument();
            doc.DocumentName = $"Invoice-{invoice.InvoiceNumber}";
            doc.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("Thermal", 280, 600);

            doc.PrintPage += (s, e) =>
            {
                if (e.Graphics is not { } g) return;
                float y = 8;
                using var titleFont = new Font("Segoe UI", 12f, FontStyle.Bold);
                using var bodyFont  = new Font("Segoe UI", 9f);
                using var smallFont = new Font("Segoe UI", 8f);
                float width = doc.DefaultPageSettings.PaperSize.Width;
                var sf = new StringFormat { Alignment = StringAlignment.Center };

                g.DrawString("الفريدة للأدوات المنزلية", titleFont, Brushes.Black, new RectangleF(0, y, width, 24), sf);
                y += 26;
                g.DrawString("السعر الشامل • ضريبة ١٤٪", smallFont, Brushes.Black, new RectangleF(0, y, width, 16), sf);
                y += 22;

                g.DrawLine(Pens.Black, 8, y, width - 8, y); y += 6;
                g.DrawString($"الفاتورة: {invoice.InvoiceNumber}", bodyFont, Brushes.Black, 8, y); y += 14;
                g.DrawString($"التاريخ: {invoice.SaleDate:yyyy/MM/dd HH:mm}", bodyFont, Brushes.Black, 8, y); y += 14;
                g.DrawString($"العميل: {invoice.CustomerName ?? "نقدي"}", bodyFont, Brushes.Black, 8, y); y += 14;
                g.DrawString($"الكاشير: {invoice.CashierName ?? "—"}", bodyFont, Brushes.Black, 8, y); y += 16;
                g.DrawLine(Pens.Black, 8, y, width - 8, y); y += 6;

                foreach (var item in invoice.Items)
                {
                    g.DrawString($"{item.Quantity}× {item.NameAr}", bodyFont, Brushes.Black, 8, y); y += 14;
                    g.DrawString($"   {item.UnitPrice:N2} × {item.Quantity} = {item.Total:N2} ج",
                        smallFont, Brushes.Black, 8, y); y += 14;
                }

                y += 4;
                g.DrawLine(Pens.Black, 8, y, width - 8, y); y += 6;
                g.DrawString($"الإجمالي:   {invoice.TotalAmount:N2} ج", bodyFont, Brushes.Black, 8, y); y += 16;
                g.DrawString($"المدفوع:    {invoice.PaidAmount:N2} ج", bodyFont, Brushes.Black, 8, y); y += 16;
                g.DrawString($"المتبقي:    {invoice.Remaining:N2} ج", bodyFont, Brushes.Black, 8, y); y += 22;

                g.DrawString("شكراً لتعاملكم معنا ◆ الفريدة", smallFont, Brushes.Black, new RectangleF(0, y, width, 18), sf);

                e.HasMorePages = false;
            };

            // If no printers are installed, show a preview dialog instead.
            bool hasPrinter = false;
            try
            {
                foreach (string name in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                { hasPrinter = true; break; }
            }
            catch { hasPrinter = false; }

            if (!hasPrinter)
            {
                MessageBox.Show(
                    $"لا توجد طابعة مثبتة على هذا الجهاز.\nرقم الفاتورة: {invoice.InvoiceNumber}\n" +
                    $"الإجمالي: {invoice.TotalAmount:N2} ج",
                    "طباعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            doc.Print();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطأ أثناء الطباعة: {ex.Message}", "خطأ",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
