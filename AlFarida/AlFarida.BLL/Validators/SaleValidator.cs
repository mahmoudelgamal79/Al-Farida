using AlFarida.Core.Models;

namespace AlFarida.BLL.Validators;

public static class SaleValidator
{
    public static (bool ok, string msg) Validate(Sale s, List<SaleItem> items)
    {
        if (items.Count == 0) return (false, "لا توجد منتجات في الفاتورة");
        if (s.PaidAmount < 0) return (false, "المبلغ المدفوع غير صحيح");
        return (true, string.Empty);
    }
}