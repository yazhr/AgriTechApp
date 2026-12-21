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
│   ├── Database/
│   │   ├── SQL/                       (Schema, sample data, reports and transactions)
│   │   └── Screenshots/               (ER and SQL execution evidence)
│   ├── Menu Screenshots/              (Console menu and BR1–BR4 evidence)
│   ├── CoverageReport/                (Generated HTML coverage report)
│   └── appsettings.json               (SQL Server connection settings)
├── AgriTechApp.Tests/                 (NUnit, Moq, and optional SQL integration tests)
└── Presentation/                     (Final project PPT/PPTX; optional until created)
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

**R3 — Most profitable crops:** Crops are grouped across all their crop cycles. Profit is calculated as gross sale revenue minus sales commission minus total input cost. R3 displays each crop's total profit, total cost, gross revenue, and commission, sorted from highest to lowest total profit. Cycles with input costs but no sales contribute a zero-revenue, negative-profit result.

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

The coverage report was prepared with **65 selected tests** and measures **87.3% line coverage** and **87.3% branch coverage**. To reproduce it with the optional SQL integration tests enabled, configure a local test-only connection string:

```powershell
$env:AGRITECH_TEST_CONNECTION_STRING = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Pooling=False"
dotnet test AgriTechApp.slnx --filter "FullyQualifiedName~AgriTechServiceTests|FullyQualifiedName~MainModuleTests|FullyQualifiedName~RegistrationMethodsAllocateIdsAndLookupQueriesReturnRows|FullyQualifiedName~ProduceLotLookupAndTotalsHandleExistingAndMissingLots|FullyQualifiedName~ReportsCalculateYieldCycleProfitAndMarketPriceInsights" --collect:"XPlat Code Coverage" --results-directory "CoverageReport\raw"
```

Generate the HTML report with ReportGenerator:

```powershell
$report = Get-ChildItem "CoverageReport\raw" -Filter "coverage.cobertura.xml" -Recurse | Sort-Object LastWriteTime -Descending | Select-Object -First 1
& "CoverageReport\.tools\reportgenerator.exe" "-reports:$($report.FullName)" "-targetdir:CoverageReport" "-reporttypes:Html;TextSummary;CsvSummary" "-title:AgriTech Code Coverage Report"
Start-Process "CoverageReport\index.html"
```

The latest HTML report is available at:

```text
AgriTechApp\CoverageReport\index.html
```

Open it from PowerShell:

```powershell
Start-Process "CoverageReport\index.html"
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

Console evidence is stored in `AgriTechApp/Menu Screenshots/`:

- Main menu and report screenshots
- `BR1.png`
- `BR2.png`
- `BR3.png`
- `BR4.png`

Jira completion and sprint-review evidence should come from the actual Jira project and trainer review.

## Project Presentation

Place the final Microsoft PowerPoint file in:

```text
Presentation\AgriTech_Project_Presentation.pptx
```

After creating the PPTX, add this link to the README:

```markdown
## Presentation

- [Download the AgriTech project presentation](Presentation/AgriTech_Project_Presentation.pptx)
```

Suggested slide order:

1. Title and team details
2. Project overview and objectives
3. Actors and key features
4. Technology and layered architecture
5. ER diagram and database relationships
6. Database constraints and 3NF design
7. Console menu screenshots
8. BR1–BR4 screenshots and explanations
9. R1–R3 and Market Price Insights
10. Business-rule and DAO implementation summary
11. Unit and integration testing
12. Coverage HTML report summary
13. Tamil language support
14. Jira/sprint evidence and work completed
15. Assumptions, limitations, and conclusion

GitHub may display a download link for a PPTX file, but previewing depends on the browser or GitHub interface. Do not upload `bin`, `obj`, or `.vs` folders to the repository.

## Assumptions

- Expected harvest date is the planned end date for crop-cycle overlap checks.
- Restricted-input use exactly 14 days before expected harvest is disallowed.
- A crop cycle becomes `Sold` when all its lots have no available quantity.
- Commission is a percentage from 0 to 100.
- SQL Server is the selected track; monetary values use C# `decimal` and SQL `DECIMAL`.

## AI Assistance

GitHub Copilot assisted with code, tests, and documentation. The project owner should review the code and be prepared to explain its design and implementation.