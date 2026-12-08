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
--  