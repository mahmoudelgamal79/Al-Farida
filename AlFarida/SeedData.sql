USE AlFaridaShowroom;
GO
--  Initial data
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
--  