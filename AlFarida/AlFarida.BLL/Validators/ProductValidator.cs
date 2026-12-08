using AlFarida.Core.Models;
using System.Data;
using System.Drawing;
using System.Text;

namespace AlFarida.BLL.Validators;

public static class ProductValidator
{
    public static (bool ok, string msg) Validate(Product p)
    {
        if (string.IsNullOrWhiteSpace(p.NameAr)) return (false, "اسم المنتج مطلوب");
        if (string.IsNullOrWhiteSpace(p.Barcode)) return (false, "الباركود مطلوب");
        if (p.CostPrice < 0) return (false, "سعر التكلفة غير صحيح");
        if (p.SalePrice <= 0) return (false, "سعر البيع مطلوب");
        if (p.SalePrice < p.CostPrice) return (false, "سعر البيع أقل من التكلفة!");
        return (true, string.Empty);
    }
}
