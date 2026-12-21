# AgriTech Precision Farming and Farm-to-Market

A menu-driven C# console application backed by SQL Server. The project keeps database queries in `Dao` and business operations and rules in `Service`, with database configuration in `Util`. See [PROJECT_DOCUMENTATION.md](PROJECT_DOCUMENTATION.md) for the complete architecture, database, business-rule, test, Jira-planning, and evidence guide.

## Project layers

- `Entity/` — domain entities matching the SQL tables and report result models.
- `Dao/` — parameterized T-SQL access and the atomic sale/stock transaction.
- `Service/` — application operations, validation, and crop-cycle business rules.
- `Exception/` — application, validation, not-found, and business-rule exceptions.
- `Util/` — SQL Server connection creation and configuration loading.
- `Main/` — interactive console menu for registration, crop-cycle operations, sales, record lookup, and reports.
- `Database/SQL/` — separate SQL Server scripts for tables, sample data, and reports/transaction demonstrations.

## Setup and run

1. In SQL Server Management Studio, execute `Database/SQL/01_CreateTables.sql`, then `Database/SQL/02_SampleData.sql`, then `Database/SQL/03_ReportsAndTransactions.sql` against the same SQL Server instance. The first script creates `AgriTechDB`; run the scripts in this order to create and seed the database and then view the reports.
2. Edit `appsettings.json` if your SQL Server instance differs from `localhost`. The sample uses Windows authentication. Alternatively, set `AGRITECH_CONNECTION_STRING` to your SQL Server connection string; do not commit credentials.
3. Run `dotnet restore` and `dotnet run` from the project directory. After database setup, use the console for routine application work and record lookups; you do not need to open a SQL tool to check IDs or transaction history.

Use menu option **14 — View records and IDs** to browse farmers, plots, crops, inputs, buyers, crop cycles, produce lots, input usage history, and sales history directly in the console. Option **15** registers a new farm input, and option **16** shows average and highest sale prices per crop, the buyer associated with the highest price, and total quantity sold. The application allocates the next ID under a database lock separately for each record type, so failed inserts do not consume IDs and normal application-created records follow the next available number. IDs are not one global sequence across all tables; direct SQL inserts or deleting existing records outside the application can affect continuity. Use the IDs shown in the console. The menu accepts dates in `yyyy-MM-dd` format and decimal values with `.` as the decimal separator.

## Implemented behavior

The menu supports farmer, plot, crop, input, and buyer registration; crop-cycle planning and sowing; input usage; recording harvests and produce lots; sales with commission; browsing master records and transaction histories; and reports for yield per acre, crop-cycle cost versus revenue, most profitable crops, and market price insights. The market report uses quantity-weighted average sale price per crop and shows its highest sale price and buyer. The service checks cycle overlap, restricted-input timing, harvest-to-lot quantities, and reserve prices. A sale insert and lot inventory update run in one SQL transaction.

## Assumptions

- A crop cycle's expected harvest date is used as the end of its planned date range for overlap checks.
- Restricted pesticide use on the date exactly 14 days before expected harvest is rejected.
- A crop cycle becomes `Sold` when all its produce lots have zero available quantity.
- Commission is entered and stored as a percentage from 0 to 100.
- SQL Server is the assigned track; monetary and quantity values use `decimal`.

## Build and test

Run these commands from the `AgriTechApp` project directory. The solution includes the application and its NUnit test project.

```powershell
dotnet restore AgriTechApp.slnx
dotnet build AgriTechApp.slnx
dotnet test AgriTechApp.slnx
```

To run only the tests:

```powershell
dotnet test ..\AgriTechApp.Tests\AgriTechApp.Tests.csproj
```

The service tests use a mocked DAO, so they do not require a live SQL Server database. The console application does require the configured database to be available.

## Screenshots and submission evidence

The ER diagram and SQL execution screenshots are stored in `Database/Screenshots/`:

- [ER diagram](Database/Screenshots/AgriTech_ER_Diagram.png.png)
- [Create tables execution](Database/Screenshots/01_CreateTables_Success.png.png)
- [Sample data execution](Database/Screenshots/02_SampleData_Success.png.png)
- [Reports and transaction script execution](Database/Screenshots/03_ReportsAndTransactions_Success.png.png)

Runtime evidence still to add in `Database/Screenshots/`: console menu; R1, R2, R3 and Market Price Insights output; restricted-input rejection; oversized-lot rejection; and a successful sale showing commission/profit. Use genuine output screenshots and avoid exposing credentials. See [PROJECT_DOCUMENTATION.md](PROJECT_DOCUMENTATION.md) for suggested filenames and the full evidence checklist.

## AI assistance

GitHub Copilot assisted with code, unit tests, and documentation. Review the project code and be prepared to explain its design and implementation during the demo.
