using AlFarida.Core.Models;
using AlFarida.DAL.Context;

namespace AlFarida.DAL.Seeders;

public static class ProductSeeder
{
    public static async Task SeedAsync(AlFaridaDbContext ctx)
    {
        if (ctx.Categories.Any()) return;

        var categories = new[]
        {
            new Category { NameAr = "أدوات منزلية" },
            new Category { NameAr = "أجهزة كهربائية" },
            new Category { NameAr = "مفروشات" },
            new Category { NameAr = "إضاءة" },
            new Category { NameAr = "أدوات مطبخ" }
        };
        ctx.Categories.AddRange(categories);
        await ctx.SaveChangesAsync();

        ctx.Products.AddRange(new[]
        {
            new Product { Barcode="6223001001", NameAr="غلاية كهربائية 1.7 لتر", CategoryID=categories[1].CategoryID, CostPrice=85,  SalePrice=130, CurrentStock=25, MinStockLevel=5,  Unit="قطعة" },
            new Product { Barcode="6223001002", NameAr="مكنسة كهربائية 2000W",   CategoryID=categories[1].CategoryID, CostPrice=350, SalePrice=480, CurrentStock=10, MinStockLevel=3,  Unit="قطعة" },
            new Product { Barcode="6223001003", NameAr="مجموعة أدوات مطبخ",      CategoryID=categories[4].CategoryID, CostPrice=45,  SalePrice=75,  CurrentStock=30, MinStockLevel=8,  Unit="طقم"  },
            new Product { Barcode="6223001004", NameAr="طقم وسائد 4 قطع",        CategoryID=categories[2].CategoryID, CostPrice=60,  SalePrice=95,  CurrentStock=8,  MinStockLevel=5,  Unit="طقم"  },
            new Product { Barcode="6223001005", NameAr="مصباح LED 12W",          CategoryID=categories[3].CategoryID, CostPrice=15,  SalePrice=28,  CurrentStock=50, MinStockLevel=10, Unit="قطعة" }
        });
        await ctx.SaveChangesAsync();
    }
}