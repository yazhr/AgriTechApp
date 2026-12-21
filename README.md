# AgriTech Precision Farming and Farm-to-Market Platform

A database-backed, layered **C# 14 / .NET 10 console application** for managing farm activities from crop planning to produce sales. It uses **Microsoft SQL Server**, T-SQL, and ADO.NET. The NUnit and Moq test suite covers business rules, console behavior, reports, and database operations.

## Actors

- **Farmer:** Registers farms and crops, plans crop cycles, records input use and harvests, lists produce, and tracks sales.
- **Buyer:** Purchases produce lots at or above their reserve price.
- **Agronomist:** Reviews crop-cycle activity, input usage, yields, and profitability reports.

## Solution Structure and Layered Architecture

```text
AgriTechApp.slnx
├── AgriTechApp/                       (Console application, .NET 10 / C# 14)
│   ├── Entity/                        (Domain entities and report models)
│   ├── Dao/                           (DAO interface and parameterized ADO.NET queries)
│   ├── Service/                       (Service interface, validation, business rules)
│   ├── Exception/                     (Custom application and rule exceptions)
│   ├── Util/                          (SQL Server connection/configuration)
│   ├── Main/                          (Menu-driven console application and localization)
│   ├── Database/SQL/
│   │   ├── 01_CreateTables.sql        (Schema and constraints)
│   │   ├── 02_SampleData.sql          (Sample records)
│   │   └── 03_ReportsAndTransactions.sql (View, reports, transaction examples)
│   └── appsettings.json               (SQL Server connection settings)
└── AgriTechApp.Tests/                 (NUnit, Moq, and optional SQL integration tests)
```

**Architecture note:** The DAO layer owns SQL access, while the Service layer applies validation and business rules. SQL queries use parameters. Sale recording uses a database transaction to insert the sale, update lot availability, and mark the crop cycle as `Sold` when all its lots are exhausted.

## Database Design and Relationships

The SQL Server schema represents nine entities:

`Farmer`, `Plot`, `Crop`, `CropCycle`, `Input`, `InputUsage`, `ProduceLot`, `Buyer`, and `Sale`.

It uses primary keys, foreign keys, unique and non-null constraints, and check constraints. `InputUsage` is the junction table for the many-to-many relationship between crop cycles and inputs.

Key relationships include:

- Farmer → Plots
- Plot → Crop cycles
- Crop → Crop cycles
- Crop cycle ↔ Inputs through `InputUsage`
- Crop cycle → Produce lots
- Produce lot → Sales
- Buyer → Sales

The SQL scripts include sample data, reporting queries, a crop-cycle financial view, and transaction examples.

## Features and Reports

| Menu option | Function |
|---|---|
| 1–4 | Register farmers, plots, crops, and buyers |
| 5–10 | Plan crop cycles, mark them sown, record inputs and harvests, list produce, and record sales |
| 11 — R1 | Yield per acre per crop |
| 12 — R2 | Crop-cycle costs, revenue, commission, and profit |
| 13 — R3 | Most profitable crops |
| 14 | Browse records and IDs, including input and sales history |
| 15 | Register a farm input and indicate whether it is restricted |
| 16 | Market Price Insights: quantity-weighted average price, highest price and buyer, and total quantity sold per crop |
| 17 | Switch menu labels, prompts, and messages between English and Tamil |
| 0 | Exit |

## Business Rules

- **BR1 — Crop-cycle overlap:** A plot cannot have overlapping planned or sown crop cycles. The expected harvest date is treated as the planned end date.
- **BR2 — Restricted input:** Restricted inputs cannot be used on or within 14 days before expected harvest. The exact 14-day boundary is rejected.
- **BR3 — Harvest quantity:** The total quantity listed in produce lots cannot exceed the recorded harvest quantity.
- **BR4 — Reserve price:** A sale price cannot be below the lot’s reserve price.

The application also prevents sales above the available lot quantity and validates IDs, dates, numeric values, and required text. The crop-cycle lifecycle is **Planned → Sown → Harvested → Sold**. Profit is calculated as sale revenue minus commission and input costs.

## Setup and Run

### 1. Create and seed the database

Run these commands from the `AgriTechApp` project directory, or execute the scripts in order in SQL Server Management Studio:

```powershell
sqlcmd -S localhost -E -C -i Database\SQL\01_CreateTables.sql
sqlcmd -S localhost -E -C -i Database\SQL\02_SampleData.sql
sqlcmd -S localhost -E -C -i Database\SQL\03_ReportsAndTransactions.sql
```

The first script creates `AgriTechDB` if needed. If your SQL Server setup differs, update `appsettings.json` or set `AGRITECH_CONNECTION_STRING`. Do not commit credentials.

### 2. Build and run the console app

```powershell
dotnet restore AgriTechApp.slnx
dotnet build AgriTechApp.slnx
dotnet run --project AgriTechApp.csproj
```

Database-backed menu options require SQL Server and the configured database to be available. Dates use `yyyy-MM-dd`; decimal values use `.` as the decimal separator.

## Tests

Run the test suite from the `AgriTechApp` directory:

```powershell
dotnet test AgriTechApp.slnx
```

The suite includes service-rule tests, console/menu tests, and optional DAO integration tests. The integration tests require a SQL Server connection with permission to create and drop databases. They create and remove a uniquely named temporary database and do not modify the application’s `AgriTechDB`.

## Coverage Report

The latest verified run passed **70 tests** and measured **93.4% line coverage** and **94.1% branch coverage**. To collect coverage with the optional SQL integration tests enabled, configure a local test-only connection string:

```powershell
$env:AGRITECH_TEST_CONNECTION_STRING = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Pooling=False"
dotnet test AgriTechApp.slnx --collect:"XPlat Code Coverage" --results-directory "..\AgriTechApp.Tests\TestResults\coverage-analysis\raw"
```

The HTML report is available at:

```text
AgriTechApp.Tests\TestResults\coverage-analysis\reports\index.html
```

Coverage results are lower when the database integration tests are skipped.

## Tamil Language Support

Menu option **17** switches farmer-facing labels, prompts, and messages between English and Tamil. Console input/output uses UTF-8. The terminal controls font selection and Tamil glyph rendering; on Windows, try **Nirmala UI** or **Latha** in Windows Terminal’s **Settings → Profiles → Defaults → Appearance**.

## Project Evidence

Database evidence is stored in `AgriTechApp/Database/Screenshots/`:

- ER diagram: `AgriTech_ER_Diagram.png.png`
- Table creation: `01_CreateTables_Success.png.png`
- Sample data: `02_SampleData_Success.png.png`
- Report and transaction scripts: `03_ReportsAndTransactions_Success.png.png`

Add genuine runtime screenshots for the console menu, reports, and business-rule demonstrations. Jira completion and sprint-review evidence should come from the actual Jira project and trainer review.

## Assumptions

- Expected harvest date is the planned end date for crop-cycle overlap checks.
- Restricted-input use exactly 14 days before expected harvest is disallowed.
- A crop cycle becomes `Sold` when all its lots have no available quantity.
- Commission is a percentage from 0 to 100.
- SQL Server is the selected track; monetary values use C# `decimal` and SQL `DECIMAL`.

## AI Assistance

GitHub Copilot assisted with code, tests, and documentation. The project owner should review the code and be prepared to explain its design and implementation.
