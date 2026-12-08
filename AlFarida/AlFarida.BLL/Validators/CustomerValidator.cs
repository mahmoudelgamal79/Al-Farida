using AlFarida.Core.Models;

namespace AlFarida.BLL.Validators;

public static class CustomerValidator
{
    public static (bool ok, string msg) Validate(Customer c)
    {
        if (string.IsNullOrWhiteSpace(c.FullNameAr)) return (false, "اسم العميل مطلوب");
        if (string.IsNullOrWhiteSpace(c.PhoneNumber)) return (false, "رقم الهاتف مطلوب");
        if (c.PhoneNumber.Length < 10) return (false, "رقم الهاتف غير صحيح");
        return (true, string.Empty);
    }
}