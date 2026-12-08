USE AlFaridaShowroom;
GO

-- ════════════════════════════════════════════════════════════

USE AlFaridaShowroom;
GO

-- Daily sales summary
CREATE OR ALTER PROCEDURE sp_DailySummary
    @Date DATE = NULL
AS
BEGIN
    SET @Date = ISNULL(@Date, CAST(GETDATE() AS DATE));
    SELECT
        COUNT(*)               AS InvoiceCount,
        SUM(TotalAmount)       AS TotalSales,
        SUM(PaidAmount)        AS TotalPaid,
        SUM(TotalAmount - PaidAmount) AS TotalDebt
    FROM Sales
    WHERE CAST(SaleDate AS DATE) = @Date
      AND Status <> 3;   -- exclude cancelled
END
GO

-- Top selling products (last N days)
CREATE OR ALTER PROCEDURE sp_TopProducts
    @Days INT = 30,
    @TopN INT = 10
AS
BEGIN
    SELECT TOP (@TopN)
        p.NameAr,
        SUM(si.Quantity)  AS TotalQty,
        SUM(si.Quantity * si.UnitPrice) AS TotalRevenue
    FROM SaleItems si
    JOIN Products  p  ON p.ProductID = si.ProductID
    JOIN Sales     s  ON s.SaleID    = si.SaleID
    WHERE s.SaleDate >= DATEADD(DAY, -@Days, GETDATE())
      AND s.Status   <> 3
    GROUP BY p.ProductID, p.NameAr
    ORDER BY TotalQty DESC;
END
GO

-- Customer debt list
CREATE OR ALTER PROCEDURE sp_CustomerDebts
AS
BEGIN
    SELECT CustomerID, FullNameAr, PhoneNumber, TotalDebt
    FROM Customers
    WHERE TotalDebt > 0
    ORDER BY TotalDebt DESC;
END
GO

PRINT '✓ Stored procedures created.';
GO

-- ════════════════════════════════════════════════════════════
--  