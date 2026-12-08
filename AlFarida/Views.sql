USE AlFaridaShowroom;
GO

-- ════════════════════════════════════════════════════════════

USE AlFaridaShowroom;
GO

-- Sales with profit
CREATE OR ALTER VIEW vw_SalesProfit AS
SELECT
    s.SaleID,
    s.InvoiceNumber,
    c.FullNameAr   AS CustomerName,
    e.FullNameAr   AS CashierName,
    s.TotalAmount,
    s.PaidAmount,
    s.TotalAmount - s.PaidAmount AS Remaining,
    SUM(si.Quantity * si.UnitPrice) AS Revenue,
    SUM(si.Quantity * si.CostPrice) AS Cost,
    SUM(si.Quantity * (si.UnitPrice - si.CostPrice)) AS Profit,
    s.SaleDate,
    s.PaymentMethod,
    s.Status
FROM Sales     s
LEFT JOIN Customers c ON c.CustomerID = s.CustomerID
LEFT JOIN Employees e ON e.EmployeeID = s.EmployeeID
LEFT JOIN SaleItems si ON si.SaleID   = s.SaleID
GROUP BY s.SaleID, s.InvoiceNumber, c.FullNameAr, e.FullNameAr,
         s.TotalAmount, s.PaidAmount, s.SaleDate, s.PaymentMethod, s.Status;
GO

-- Low stock view
CREATE OR ALTER VIEW vw_LowStock AS
SELECT
    p.ProductID, p.Barcode, p.NameAr,
    cat.NameAr   AS CategoryName,
    p.CurrentStock,
    p.MinStockLevel,
    p.MinStockLevel - p.CurrentStock AS Shortage
FROM Products p
LEFT JOIN Categories cat ON cat.CategoryID = p.CategoryID
WHERE p.CurrentStock <= p.MinStockLevel AND p.IsActive = 1;
GO

-- Inventory value view
CREATE OR ALTER VIEW vw_InventoryValue AS
SELECT
    p.ProductID, p.Barcode, p.NameAr,
    p.CostPrice, p.SalePrice,
    p.CurrentStock,
    p.CurrentStock * p.CostPrice  AS StockCostValue,
    p.CurrentStock * p.SalePrice  AS StockSaleValue
FROM Products p
WHERE p.IsActive = 1;
GO

PRINT '✓ Views created.';
GO
