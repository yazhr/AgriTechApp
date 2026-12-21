# AgriTech Precision Farming and Farm-to-Market Platform

## 1. Project overview

AgriTechApp is a layered, menu-driven C# console application for smallholder farm planning and farm-to-market sales. It uses SQL Server for persistent data and supports the Farmer, Buyer, and Agronomist workflows described in the capstone case study. The application is not a web app or REST API; users interact through the console menu.

### Goals

- Maintain farmer, plot, crop, input, buyer, crop-cycle, produce-lot, and sale data.
- Enforce operational rules before data changes are persisted.
- Track input cost, sales revenue, and commission to support crop-cycle profit analysis.
- Provide required production reports and an optional market-price insight report.

## 2. Technology and solution structure

- Language/runtime: C# on .NET 10 (the project targets `net10.0`).
- Database: Microsoft SQL Server using T-SQL and `Microsoft.Data.SqlClient`.
- Money and quantities: C# `decimal` and SQL `DECIMAL` columns.
- Tests: NUnit with Moq for DAO/service isolation.
- Solution: `AgriTechApp.slnx`.

| Folder | Responsibility |
|---|---|
| `Entity/` | Encapsulated domain entities and report result models. |
| `Dao/` | `IAgriTechDao` contract and `AgriTechDao` SQL Server access. |
| `Service/` | `IAgriTechService` contract, validation, and business rules. |
| `Exception/` | Project base exception and validation, business-rule, and not-found exceptions. |
| `Util/` | SQL Server connection creation from settings/environment configuration. |
| `Main/` | UTF-8 console input/output, input validation, console menu loop, report display, and friendly exception handling. |
| `Database/SQL/` | Separate SQL Server scripts for tables, sample data, reports, and transaction examples. |
| `Database/Screenshots/` | ER diagram and database execution screenshots. |
| `AgriTechApp.Tests/` | NUnit tests for service behavior, rule checks, and report delegation/results. |

## 3. Functional scope

### Required functional requirements

| Ref | Implemented capability |
|---|---|
| FR1 | Register farmers, plots, crops, buyers, and farm inputs. |
| FR2 | Plan crop cycles, mark them sown, and record input usage with quantity, date, and cost. |
| FR3 | Record harvests and list produce lots after harvest. |
| FR4 | Record sales to buyers with a commission rate and update lot availability atomically. |
| FR5 | Analyse crop-cycle costs, revenue, commission, and profit. |

### Console menu

The menu provides options for registration and crop-cycle lifecycle actions, lot listing, sales, browsing IDs/history, and reports. The current report choices are:

- **R1 — Yield per acre per crop**
- **R2 — Cost versus revenue per crop cycle**
- **R3 — Most profitable crops**
- **Optional — Market Price Insights:** quantity-weighted average sale price per crop, highest sale price, buyer associated with that highest price, and total quantity sold (menu option 16)

Invalid menu choices and invalid typed values produce validation messages. Application, SQL, and configuration errors are surfaced to the user rather than treated as success.

## 4. Database design

The schema is created by `Database/SQL/01_CreateTables.sql` and represents all nine required domain entities:

1. `Farmer`
2. `Plot`
3. `Crop`
4. `CropCycle`
5. `Input`
6. `InputUsage`
7. `ProduceLot`
8. `Buyer`
9. `Sale`

### Relationships

- Farmer **1-to-many** Plot.
- Plot **1-to-many** CropCycle.
- Crop **1-to-many** CropCycle.
- CropCycle **many-to-many** Input, implemented using `InputUsage` as a junction/transaction table. Each usage row records quantity, cost, and date.
- CropCycle **1-to-many** ProduceLot.
- ProduceLot **1-to-many** Sale over time.
- Buyer **1-to-many** Sale.

The schema uses primary keys, foreign keys, unique constraints, non-null constraints, and check constraints for applicable values (positive areas/quantities, valid status, non-negative costs/prices, and commission between 0 and 100).

### Database scripts and execution order

Run these scripts in SQL Server Management Studio against the intended SQL Server instance, in this order:

1. `Database/SQL/01_CreateTables.sql` — creates `AgriTechDB` if needed and creates the nine tables.
2. `Database/SQL/02_SampleData.sql` — inserts sample master and transaction data when the Farmer table is empty.
3. `Database/SQL/03_ReportsAndTransactions.sql` — creates `dbo.vw_CropCycleFinancialSummary`, demonstrates commit/rollback transactions, and runs R1-R3 plus the optional market-price report.

The sample data script includes at least five rows for each master entity and at least 15 input-usage and 15 sale rows. The financial view combines input costs and sales/commission by cycle. Run the scripts on a development/demo database because the reports script includes a committed demonstration sale (guarded against repeat insertion) and a rollback demonstration.

### Transaction behavior

The application sale operation uses a SQL transaction to check lot availability and reserve price, insert the sale, decrement remaining quantity, and update the crop-cycle status when all of its lots are exhausted. Application-created record IDs are allocated as the next available ID per table while holding a table lock in a transaction; this avoids gaps from failed application inserts and serializes concurrent inserts of the same record type. IDs are table-local, not a single sequence shared by all entities. Manual SQL inserts/deletes can still create gaps. The SQL report script also contains commit and rollback demonstrations for the database deliverable.

## 5. Business rules and lifecycle

- **BR1 — Cycle overlap:** a plot cannot have overlapping planned or sown crop cycles; the expected harvest date is the planned end date.
- **BR2 — Restricted input:** a restricted input cannot be used on or within the 14-day period before expected harvest (including the date exactly 14 days before harvest, per the project assumption).
- **BR3 — Harvest/listing quantity:** total produce listed for a cycle cannot exceed its recorded harvested quantity.
- **BR4 — Reserve price:** a sale cannot be made below the produce lot's reserve price. Sale quantity also cannot exceed the lot's remaining available quantity.
- **Lifecycle:** Planned → Sown → Harvested → Sold. A cycle becomes Sold when every produce lot for that cycle has no available quantity.
- **Profit:** gross sale revenue less sale commission and input costs. Commission is supplied as a percentage from 0 to 100.

The service validates IDs, required text, dates, numeric ranges, lifecycle stage, and these business rules. Violations raise project exceptions and are displayed by the console application. Specific exceptions distinguish overlapping crop cycles, restricted-input timing, produce exceeding harvest, below-reserve sales, and insufficient produce, alongside input-validation and record-not-found exceptions.

## 6. Configuration and running the application

`appsettings.json` contains the SQL Server connection string. The application also accepts `AGRITECH_CONNECTION_STRING` as an environment-variable override. Do not commit credentials; use local settings or an environment variable for non-Windows-authenticated instances.

From the `AgriTechApp` directory:

```powershell
dotnet restore AgriTechApp.slnx
dotnet build AgriTechApp.slnx
dotnet run --project AgriTechApp.csproj
```

The configured SQL Server and `AgriTechDB` must be available to use database-backed menu options. Dates are entered as `yyyy-MM-dd`; decimal values use `.` as the decimal separator.

## 7. Tests and verification

Run all solution tests from the `AgriTechApp` directory:

```powershell
dotnet test AgriTechApp.slnx
```

Run only the test project:

```powershell
dotnet test ..\AgriTechApp.Tests\AgriTechApp.Tests.csproj
```

The verified run discovered and passed **70 tests (70 passed, 0 failed)**, including menu/input flow tests and DAO integration tests against a temporary SQL Server database created and dropped by the test fixture. The integration fixture runs only when `AGRITECH_TEST_CONNECTION_STRING` points to a SQL Server `master` connection that has permission to create/drop databases; otherwise those database integration tests are skipped, while unit tests still run. The suite exercises registration, rule checks and boundaries, lifecycle changes, database transactions, reports, validation paths, and localization.

To reproduce Cobertura collection and generate the HTML report from this directory, configure the local test-only administrator connection (do not use production credentials) and run:

```powershell
$env:AGRITECH_TEST_CONNECTION_STRING = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Pooling=False"
dotnet test AgriTechApp.slnx --collect:"XPlat Code Coverage" --results-directory "..\AgriTechApp.Tests\TestResults\coverage-analysis\raw"
dotnet tool install dotnet-reportgenerator-globaltool --tool-path "..\AgriTechApp.Tests\TestResults\coverage-analysis\.tools"
$coverageFile = Get-ChildItem "..\AgriTechApp.Tests\TestResults\coverage-analysis\raw" -Filter "coverage.cobertura.xml" -Recurse | Sort-Object LastWriteTime -Descending | Select-Object -First 1
& "..\AgriTechApp.Tests\TestResults\coverage-analysis\.tools\reportgenerator.exe" "-reports:$($coverageFile.FullName)" "-targetdir:..\AgriTechApp.Tests\TestResults\coverage-analysis\reports" "-reporttypes:Html;TextSummary" "-title:AgriTech Coverage Report"
```

With all 70 tests enabled, the verified Cobertura run measured **93.4% line coverage** and **94.1% branch coverage**. The generated detailed HTML report is at `..\AgriTechApp.Tests\TestResults\coverage-analysis\reports\index.html`. Coverage differs when the isolated database tests are skipped. These integration tests validate database operations using the project schema/view; they do not replace running the sample-data and demo scripts against the intended database.

## 8. Evidence and screenshot locations

All project evidence belongs in `Database/Screenshots/`. The current repository includes:

| Evidence | File |
|---|---|
| ER diagram | [`AgriTech_ER_Diagram.png.png`](Database/Screenshots/AgriTech_ER_Diagram.png.png) |
| Create tables execution | [`01_CreateTables_Success.png.png`](Database/Screenshots/01_CreateTables_Success.png.png) |
| Sample data execution | [`02_SampleData_Success.png.png`](Database/Screenshots/02_SampleData_Success.png.png) |
| Reports/transactions execution | [`03_ReportsAndTransactions_Success.png.png`](Database/Screenshots/03_ReportsAndTransactions_Success.png.png) |

Add the following runtime/demo screenshots to the same folder and link them in the README when captured:

- `Console_Menu.png`
- `R1_YieldPerAcre.png`
- `R2_CycleFinancials.png`
- `R3_MostProfitableCrops.png`
- `MarketPriceInsights.png`
- `Demo_RestrictedInputRejected.png`
- `Demo_OversizedLotRejected.png`
- `Demo_SaleCommissionAndProfit.png`

Capture genuine application/SQL Server output; do not use placeholder or fabricated screenshots. Keep credentials and sensitive connection information out of screenshots.

## 9. Jira organization

The Jira project is intended to track the work in three epics corresponding to the capstone sprint plan. If the epics already exist, use their actual Jira names and keys; this document does not assume or invent those IDs.

| Suggested epic scope | Stories/tasks to group under it |
|---|---|
| Sprint 1 — Database and Domain Model | ER diagram, nine-table schema/constraints, sample data, report SQL, entity classes. |
| Sprint 2 — Data Access and Business Logic | Settings/connection, DAO/service contracts and implementation, custom exceptions, parameterized CRUD, business rules, sale transaction. |
| Sprint 3 — Console, Testing, and Delivery | Menu and validation, required reports, optional market-price report, 15+ unit tests, README/project documentation, screenshots, final submission. |

For each Jira story, keep its description, acceptance criteria, subtasks, assignee, status, and sprint consistent with work actually completed. Attach/link the SQL and screenshot evidence from `Database/Screenshots/` where appropriate. Do not claim a sprint date, acceptance result, or final submission unless it occurred and can be evidenced.

## 10. Assumptions and known limitations

- Expected harvest date is used as the crop-cycle end date for overlap checks.
- Restricted input usage exactly 14 days before expected harvest is rejected.
- Commission is recorded as a percentage, not a currency amount.
- The current `appsettings.json` uses a local SQL Server/Windows-authentication example; change it for the target environment without committing credentials.
- DAO integration tests use a disposable, uniquely named SQL Server database and require `AGRITECH_TEST_CONNECTION_STRING` with create/drop database permissions; they are skipped when the variable is unset. The test fixture does not modify the configured `AgriTechDB`.
- Application runtime screenshots listed above should only be marked complete once added to the screenshots folder and linked from the README/Jira.
- Jira completion and sprint-review evidence must be captured from the actual Jira board and trainer review; they cannot be inferred from source code or generated as project evidence.

## 11. Optional Tamil console language and display

The main menu option **17 — Switch language (English/Tamil)** toggles the console interface between English and Tamil. Farmer-facing menu labels, record browsing labels, input prompts, validation messages, and operation/report output are localized. Console input/output is configured for UTF-8. Names and other values entered by users or loaded from the database are displayed as stored. The language switch is session-only, starts in English after each launch, and does not translate data values.

A console app cannot bundle or select a font, set a separate font for Tamil, or control the terminal's Tamil text-shaping/rendering. The host terminal owns those settings; therefore the font used to edit the source code may differ from the font used by the running console. For Windows, launch the app in the standalone **Windows Terminal** app, then open **Settings → Profiles → Defaults → Appearance**. Try **Nirmala UI** or **Latha**, increase font size as needed, save, and open a new PowerShell tab before running the app. If available, `Cascadia Mono, Nirmala UI` provides a monospaced primary font with Tamil fallback. If Tamil glyphs still look joined or unclear, try the other font or another terminal host: changing UTF-8 settings or application code cannot correct a terminal's font-shaping limitation. The Visual Studio-hosted Developer PowerShell may render differently from standalone Windows Terminal.

## 12. AI assistance disclosure

GitHub Copilot assisted with code, tests, and documentation. The project owner should review the implementation and be prepared to explain the data model, business rules, SQL queries, transaction behavior, and test coverage during the capstone demo.
