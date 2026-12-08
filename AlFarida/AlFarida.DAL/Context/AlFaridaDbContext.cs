using AlFarida.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace AlFarida.DAL.Context;

public class AlFaridaDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Discount> Discounts => Set<Discount>();

    protected override void OnConfiguring(DbContextOptionsBuilder opt) => opt.UseSqlServer(
    "Server=.\\SQLEXPRESS;Database=AlFaridaShowroom;" +
    "Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Employee>(e => { e.HasKey(x => x.EmployeeID); });
        mb.Entity<Category>(e => { e.HasKey(x => x.CategoryID); });
        mb.Entity<Supplier>(e => { e.HasKey(x => x.SupplierID); });

        mb.Entity<Product>(e => {
            e.HasKey(x => x.ProductID);
            e.Property(x => x.CostPrice).HasPrecision(18, 2);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.Ignore(x => x.IsLowStock);
            e.Ignore(x => x.ProfitMargin);
            e.HasOne(x => x.Category).WithMany(c => c.Products)
             .HasForeignKey(x => x.CategoryID).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Supplier).WithMany(s => s.Products)
             .HasForeignKey(x => x.SupplierID).OnDelete(DeleteBehavior.SetNull);
        });

        mb.Entity<Customer>(e => {
            e.HasKey(x => x.CustomerID);
            e.Property(x => x.TotalDebt).HasPrecision(18, 2);
        });

        mb.Entity<Sale>(e => {
            e.HasKey(x => x.SaleID);
            e.Property(x => x.SubTotal).HasPrecision(18, 2);
            e.Property(x => x.Discount).HasPrecision(18, 2);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.PaidAmount).HasPrecision(18, 2);
            e.Ignore(x => x.Remaining);
            e.HasOne(x => x.Customer).WithMany(c => c.Sales)
             .HasForeignKey(x => x.CustomerID).OnDelete(DeleteBehavior.SetNull);
            e.HasMany(x => x.Items).WithOne(i => i.Sale)
             .HasForeignKey(i => i.SaleID).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<SaleItem>(e => {
            e.HasKey(x => x.SaleItemID);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.CostPrice).HasPrecision(18, 2);
            e.Ignore(x => x.TotalPrice);
            e.Ignore(x => x.TotalCost);
            e.Ignore(x => x.Profit);
        });

        mb.Entity<StockMovement>(e => { e.HasKey(x => x.MovementID); });

        mb.Entity<PurchaseOrder>(e => {
            e.HasKey(x => x.PurchaseOrderID);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
        });

        mb.Entity<PurchaseOrderItem>(e => {
            e.HasKey(x => x.PurchaseOrderItemID);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Ignore(x => x.TotalCost);
        });

        mb.Entity<ActivityLog>(e => { e.HasKey(x => x.LogID); });

        mb.Entity<Discount>(e => {
            e.HasKey(x => x.DiscountID);
            e.Property(x => x.Percentage).HasPrecision(5, 2);
        });
    }
}