-- ═══════════════════════════════════════════════════════════
--  CreateDatabase.sql  –  Al-Farida Showroom
--  Run once on SQL Server Express
-- ═══════════════════════════════════════════════════════════

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AlFaridaShowroom')
BEGIN
    CREATE DATABASE AlFaridaShowroom;
END
GO

USE AlFaridaShowroom;
GO

-- ── Employees ────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employees' AND xtype='U')
CREATE TABLE Employees (
    EmployeeID   INT           IDENTITY(1,1) PRIMARY KEY,
    FullNameAr   NVARCHAR(120) NOT NULL,
    Username     NVARCHAR(60)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role         INT           NOT NULL DEFAULT 2,   -- 0=Admin,1=Manager,2=Cashier
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedAt    DATETIME2     NOT NULL DEFAULT GETDATE()
);
GO

-- ── Categories ────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
CREATE TABLE Categories (
    CategoryID INT           IDENTITY(1,1) PRIMARY KEY,
    NameAr     NVARCHAR(80)  NOT NULL,
    Notes      NVARCHAR(200) NULL
);
GO

-- ── Suppliers ─────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Suppliers' AND xtype='U')
CREATE TABLE Suppliers (
    SupplierID INT           IDENTITY(1,1) PRIMARY KEY,
    NameAr     NVARCHAR(120) NOT NULL,
    Phone      NVARCHAR(20)  NOT NULL,
    Address    NVARCHAR(200) NULL
);
GO

-- ── Products ──────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
CREATE TABLE Products (
    ProductID     INT            IDENTITY(1,1) PRIMARY KEY,
    Barcode       NVARCHAR(40)   NOT NULL UNIQUE,
    NameAr        NVARCHAR(120)  NOT NULL,
    CategoryID    INT            NULL REFERENCES Categories(CategoryID),
    SupplierID    INT            NULL REFERENCES Suppliers(SupplierID),
    CostPrice     DECIMAL(18,2)  NOT NULL DEFAULT 0,
    SalePrice     DECIMAL(18,2)  NOT NULL DEFAULT 0,
    CurrentStock  INT            NOT NULL DEFAULT 0,
    MinStockLevel INT            NOT NULL DEFAULT 5,
    Unit          NVARCHAR(20)   NULL,
    IsActive      BIT            NOT NULL DEFAULT 1
);
GO

-- ── Customers ─────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Customers' AND xtype='U')
CREATE TABLE Customers (
    CustomerID  INT            IDENTITY(1,1) PRIMARY KEY,
    FullNameAr  NVARCHAR(120)  NOT NULL,
    PhoneNumber NVARCHAR(20)   NOT NULL,
    Address     NVARCHAR(200)  NULL,
    TotalDebt   DECIMAL(18,2)  NOT NULL DEFAULT 0,
    CreatedAt   DATETIME2      NOT NULL DEFAULT GETDATE()
);
GO

-- ── Sales ─────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Sales' AND xtype='U')
CREATE TABLE Sales (
    SaleID        INT            IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(40)   NOT NULL UNIQUE,
    CustomerID    INT            NULL REFERENCES Customers(CustomerID),
    EmployeeID    INT            NOT NULL REFERENCES Employees(EmployeeID),
    SubTotal      DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Discount      DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TotalAmount   DECIMAL(18,2)  NOT NULL DEFAULT 0,
    PaidAmount    DECIMAL(18,2)  NOT NULL DEFAULT 0,
    PaymentMethod INT            NOT NULL DEFAULT 0,   -- 0=Cash
    Status        INT            NOT NULL DEFAULT 1,   -- 1=Completed
    SaleDate      DATETIME2      NOT NULL DEFAULT GETDATE(),
    Notes         NVARCHAR(300)  NULL
);
GO

-- ── SaleItems ─────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SaleItems' AND xtype='U')
CREATE TABLE SaleItems (
    SaleItemID    INT            IDENTITY(1,1) PRIMARY KEY,
    SaleID        INT            NOT NULL REFERENCES Sales(SaleID) ON DELETE CASCADE,
    ProductID     INT            NOT NULL REFERENCES Products(ProductID),
    ProductNameAr NVARCHAR(120)  NOT NULL,
    Barcode       NVARCHAR(40)   NOT NULL,
    Quantity      INT            NOT NULL,
    UnitPrice     DECIMAL(18,2)  NOT NULL,
    CostPrice     DECIMAL(18,2)  NOT NULL DEFAULT 0
);
GO

-- ── StockMovements ────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StockMovements' AND xtype='U')
CREATE TABLE StockMovements (
    MovementID   INT            IDENTITY(1,1) PRIMARY KEY,
    ProductID    INT            NOT NULL REFERENCES Products(ProductID),
    Type         INT            NOT NULL,   -- 0=In,1=Out,2=Return,3=Adjustment
    Quantity     INT            NOT NULL,
    Reference    NVARCHAR(60)   NULL,
    EmployeeID   INT            NOT NULL REFERENCES Employees(EmployeeID),
    MovementDate DATETIME2      NOT NULL DEFAULT GETDATE(),
    Notes        NVARCHAR(200)  NULL
);
GO

-- ── PurchaseOrders ────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PurchaseOrders' AND xtype='U')
CREATE TABLE PurchaseOrders (
    PurchaseOrderID INT            IDENTITY(1,1) PRIMARY KEY,
    SupplierID      INT            NULL REFERENCES Suppliers(SupplierID),
    OrderDate       DATETIME2      NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Status          NVARCHAR(20)   NOT NULL DEFAULT 'Pending'
);
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PurchaseOrderItems' AND xtype='U')
CREATE TABLE PurchaseOrderItems (
    PurchaseOrderItemID INT           IDENTITY(1,1) PRIMARY KEY,
    PurchaseOrderID     INT           NOT NULL REFERENCES PurchaseOrders(PurchaseOrderID) ON DELETE CASCADE,
    ProductID           INT           NOT NULL REFERENCES Products(ProductID),
    Quantity            INT           NOT NULL,
    UnitCost            DECIMAL(18,2) NOT NULL
);
GO

-- ── ActivityLogs ─────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ActivityLogs' AND xtype='U')
CREATE TABLE ActivityLogs (
    LogID      INT            IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT            NOT NULL REFERENCES Employees(EmployeeID),
    Action     NVARCHAR(120)  NOT NULL,
    Details    NVARCHAR(500)  NULL,
    LogDate    DATETIME2      NOT NULL DEFAULT GETDATE()
);
GO

-- ── Discounts ─────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Discounts' AND xtype='U')
CREATE TABLE Discounts (
    DiscountID INT           IDENTITY(1,1) PRIMARY KEY,
    NameAr     NVARCHAR(80)  NOT NULL,
    Percentage DECIMAL(5,2)  NOT NULL,
    IsActive   BIT           NOT NULL DEFAULT 1,
    ExpiresAt  DATETIME2     NULL
);
GO

PRINT '✓ Database schema created successfully.';
GO

-- ════════════════════════════════════════════════════════════
--  SeedData.sql  –  Initial data
-- ════════════════════════════════════════════════════════════

USE AlFaridaShowroom;
GO

-- Admin user (password: admin123  – bcrypt hash)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE Username = 'admin')
INSERT INTO Employees (FullNameAr, Username, PasswordHash, Role, IsActive)
VALUES (N'المدير العام', 'admin',
        '$2a$11$YourBcryptHashHere',   -- replace with BCrypt.HashPassword("admin123")
        0, 1);
GO

-- Sample categories
INSERT INTO Categories (NameAr) VALUES
  (N'أدوات منزلية'),
  (N'أجهزة كهربائية'),
  (N'مفروشات'),
  (N'إضاءة'),
  (N'أدوات مطبخ');
GO

-- Sample products
INSERT INTO Products (Barcode, NameAr, CategoryID, CostPrice, SalePrice, CurrentStock, MinStockLevel, Unit)
VALUES
  ('6223001001', N'غلاية كهربائية 1.7 لتر',  2,  85.00, 130.00, 25, 5, N'قطعة'),
  ('6223001002', N'مكنسة كهربائية 2000W',     2, 350.00, 480.00, 10, 3, N'قطعة'),
  ('6223001003', N'مجموعة أدوات مطبخ',        5,  45.00,  75.00, 30, 8, N'طقم'),
  ('6223001004', N'طقم وسائد 4 قطع',          3,  60.00,  95.00,  8, 5, N'طقم'),
  ('6223001005', N'مصباح LED 12W',            4,  15.00,  28.00, 50,10, N'قطعة');
GO

PRINT '✓ Seed data inserted.';
GO

-- ════════════════════════════════════════════════════════════
--  StoredProcedures.sql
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
--  Views.sql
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
