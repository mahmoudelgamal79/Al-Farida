# Al-Farida Point-of-Sale and Inventory System

## Project overview

Al-Farida is a Windows desktop application for operating a small retail showroom. It brings point-of-sale transactions, product and stock management, customer balances, supplier purchasing, and business reporting into one Arabic, right-to-left interface.

The system is intended to help a store employee complete a sale, keep stock and customer balances consistent, and let managers review activity without maintaining separate spreadsheets for each task.

## Problem and objectives

Retail operations often keep sales, stock counts, customer debts, and reports in separate places. This makes it harder to find the correct product, spot low stock, calculate outstanding balances, and understand sales performance.

The project aims to:

- Record sales and invoices from a single checkout screen.
- Track stock changes caused by sales, returns, purchases, and manual adjustments.
- Maintain products, categories, suppliers, and customers.
- Calculate and display customer debt and payments.
- Provide dashboards and date-filtered sales, profit, inventory, and debt reports.
- Support multiple employee roles, invoice printing, CSV export, and database backup.

## Main users and roles

The application defines four roles:

- **Admin:** store administration, including user management and settings.
- **Manager:** operational management such as product, stock, and report work.
- **Cashier:** point-of-sale, returns, and related daily operations.
- **Employee:** a general role represented in the permission matrix.

The project includes a `PermissionManager` and a role-permission screen. Access rules are currently defined in application code; the permissions screen displays the matrix and explains that it is not editable there.

## Main features

### Point of sale

Employees can build a cart by entering or scanning a product barcode, select a customer and payment method, apply a discount, enter the amount paid, and complete the invoice. The checkout view calculates subtotal, discount, total, and change.

When a sale is saved, the business layer validates the cart, checks product activity and available stock, generates an invoice number in the `INV-YYYY-000001` format, updates stock, records stock movements, and updates customer debt for an underpaid customer sale. These writes are grouped in a database transaction so the sale and associated stock changes succeed or roll back together.

### Invoices and returns

The application provides invoice history, suspended/held invoices, and a returns workflow. Returns validate quantities against the original sale, restore stock, record a return stock movement, adjust sale totals and customer debt, and update the sale status when all items have been returned.

Invoices can be printed using the Windows printing API. Store settings include the invoice footer message.

### Products and stock

The product area supports product search, barcode lookup, product editing, and category/supplier association. Inventory screens show current quantities and low-stock status. Manual stock adjustments create a corresponding stock movement, preserving an audit trail of quantity changes.

### Customers and debt

Customer records store contact information and total debt. The customer area supports viewing customers with debt and recording payments. The business layer prevents deleting a customer with an outstanding balance.

### Suppliers and purchase orders

Supplier records can be maintained and associated with products. Purchase orders and purchase-order items track expected incoming stock and purchase costs.

### Dashboard and reports

The dashboard presents sales and stock summaries, recent transactions, low-stock items, and chart-style visualizations. Separate pages provide sales, profit, inventory, and customer-debt reporting. The sales, profit, and invoice-history pages share a date-range filter. Report data can be exported as CSV.

### Settings and maintenance

Settings include store details, invoice footer text, user management, backup, and the visual theme information. Store details are saved as JSON under the current user's application data directory. Database backups are written as timestamped `.bak` files to a selected folder.

## Application architecture

The solution is divided into five projects:

| Project | Responsibility |
| --- | --- |
| `AlFarida.UI` | Windows Forms screens, navigation, controls, dialogs, themes, printing, and user interaction. |
| `AlFarida.BLL` | Business services, validation, session/role helpers, and operations such as checkout, returns, inventory, and reporting. |
| `AlFarida.DAL` | Entity Framework Core database context, repositories, entity configuration, and startup seeders. |
| `AlFarida.Core` | Shared domain models, DTOs, enums, and service/repository interfaces. |
| `AlFarida.Reports` | Separate reporting project included in the solution and referenced by the UI. |

Typical data flow is:

```text
Windows Forms page (AlFarida.UI)
        ↓
Business service and validation (AlFarida.BLL)
        ↓
Repository / EF Core DbContext (AlFarida.DAL)
        ↓
SQL Server Express (AlFaridaShowroom)
```

The UI is hosted in a main shell with a sidebar and page routing. The shell creates the selected screen and hosts it in the content area. Shared controls and a central theme class keep common elements such as cards, buttons, tables, and date filters consistent.

## Technology and implementation details

- **Language:** C#.
- **Framework:** .NET 8 for Windows.
- **Desktop UI:** Windows Forms, with Arabic labels and right-to-left layout.
- **Database:** Microsoft SQL Server Express, database name `AlFaridaShowroom`.
- **ORM:** Entity Framework Core 8.0.8 with the SQL Server provider.
- **Database access:** a `DbContext` plus repositories and business services.
- **Authentication:** active employee lookup and BCrypt password-hash verification.
- **Printing:** `System.Drawing.Printing.PrintDocument` for a compact invoice printout.
- **Barcode/QR utilities:** ZXing.Net-backed helpers are present in the business layer.
- **Report export:** reports build tabular data and export CSV in UTF-8.
- **Configuration storage:** JSON for store-specific display and invoice settings.

The UI project also declares packages including ClosedXML, FastReport.OpenSource, Guna.UI2.WinForms, and QRCoder. Not every declared package is directly used by the current screens; the CSV helper, for example, writes CSV directly rather than creating an Excel workbook.

## Data model

The EF Core context exposes the following 12 tables:

| Table / entity | Purpose |
| --- | --- |
| `Employees` | Login accounts, password hashes, roles, and active status. |
| `Categories` | Product classification. |
| `Suppliers` | Supplier contact information. |
| `Products` | Barcode, name, price, cost, stock, minimum stock, and category/supplier links. |
| `Customers` | Customer contacts and current total debt. |
| `Sales` | Invoice header, employee/customer, totals, payment, status, and date. |
| `SaleItems` | Invoice lines with product identity and a snapshot of name, barcode, price, and cost. |
| `StockMovements` | Stock-in, stock-out, return, and adjustment history. |
| `PurchaseOrders` | Supplier order header, date, total, and status. |
| `PurchaseOrderItems` | Product, quantity, and unit cost for each purchase order line. |
| `ActivityLogs` | User-linked activity records. |
| `Discounts` | Named percentage discounts and active/expiry fields. |

Important relationships include products to categories and suppliers; sales to customers and employees; sale items to sales and products; and purchase-order items to purchase orders and products. Sale and purchase-order items are deleted with their parent record where configured as cascades. Product/customer links are configured to become null when their related record is removed.

## Database setup and first run

1. Install a compatible .NET 8 SDK and SQL Server Express on Windows.
2. Ensure the local SQL Server instance is named `SQLEXPRESS` and is running.
3. Open `AlFarida.slnx` in Visual Studio and build/run `AlFarida.UI` as the startup project.
4. At startup, the application calls Entity Framework's `EnsureCreated()` to create the database/schema if it does not exist, then runs the admin and sample-product seeders.
5. On a fresh database, the seed admin account is `admin` with password `admin123`. Change this password before using the system with real store data.

The connection currently used by `AlFaridaDbContext` is Windows-integrated authentication to `localhost\SQLEXPRESS`, database `AlFaridaShowroom`, with `TrustServerCertificate=True`. The same connection string is also present in `AlFarida.UI/appsettings.json`; the context currently configures its connection directly in code.

Database scripts are supplied at the solution root: `CreateDatabase.sql`, `DatabaseScripts.sql`, `SeedData.sql`, `StoredProcedures.sql`, `Views.sql`, and `BackupScripts.sql`.

## Important implementation notes

- The DAL project contains a migrations folder entry, but no generated EF Core migrations are currently present. Startup uses `EnsureCreated()`. That creates a missing database, but it does not evolve an already-existing schema when the model changes. For future schema changes, add and apply EF migrations or provide explicit upgrade scripts.
- The database connection string is duplicated between code and `appsettings.json`; currently the code value is the one used by `AlFaridaDbContext`.
- Some capabilities, such as discounts, activity logs, and the separate reports project, have model/schema support even when a full standalone workflow is not exposed on the main navigation.
- The sample login credentials are suitable only for a fresh demonstration database and should be changed before real use.

## Suggested demonstration flow

1. Sign in with an employee account.
2. Open **Products** and show the seeded products and barcode search.
3. Open **Point of Sale**, add an item by barcode, select a customer/payment method, and complete a sale.
4. Open **Invoice History** to locate the created invoice, then demonstrate printing or a return.
5. Show the stock change in **Inventory** or **Stock Movements** and point out the recorded movement.
6. Open the dashboard or a date-filtered report and demonstrate CSV export.
7. Show the settings page, including the database connection check and backup option.

## Build

From Visual Studio, build the `AlFarida.UI` startup project or build the solution. The UI project references the Core, BLL, DAL, and Reports projects, so they are built as part of the application build.

