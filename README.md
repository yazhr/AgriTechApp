<img width="1918" height="1078" alt="Screenshot 2026-12-19 092214" src="https://github.com/user-attachments/assets/872607d6-4077-4315-885c-ec80fd1566ab" /># 🌱 AgriTech — From Farm Planning to Market Sales

**🌾 From seed to sale, one console: AgriTech plans your crop, tracks every rupee spent, and carries the harvest to the buyer, with the profit worked out and Tamil labels for the farmer.**

AgriTech is a menu-driven C# console application for managing farm operations from crop-cycle planning through produce sales. It uses Microsoft SQL Server to store farm records, enforce business rules, and generate yield, financial, profitability, and market-price reports.

> **Application:** Console app  
> **Runtime:** .NET 10  
> **Database:** Microsoft SQL Server  
> **Latest verified test run:** 71 passed, 0 failed, 0 skipped, with SQL integration tests enabled

<img width="603" height="421" alt="Menu" src="https://github.com/user-attachments/assets/3a08ae4d-853e-4a00-b8c2-a7321df1d817" />

## Project at a glance

Farmers can register farm resources, plan crop cycles, record input use and harvests, list produce lots, and record sales to buyers. The application tracks input costs, sale revenue, and commission to support financial reporting.

The application uses a layered design:

```text
Console menu → Service and business rules → DAO and data access → SQL Server
```

## Features

- Register farmers, plots, crops, buyers, and agricultural inputs.
- Plan crop cycles and track their lifecycle.
- Record input use, harvests, produce lots, and sales.
- Enforce operational rules before database changes are made.
- Browse saved records and identifiers.
- View yield, cost-versus-revenue, crop-profitability, and market-price reports.
- Switch menu labels, prompts, and messages between English and Tamil.
- Run automated service, menu, and SQL DAO tests.

## Project structure

```text
AgriTech/                              # Repository root
├── AgriTech.pptx                      # Project presentation (8 slides)
├── AgriTechApp/
│   ├── AgriTechApp.slnx               # Solution file
│   ├── AgriTechApp.csproj             # Console application project
│   ├── Program.cs
│   ├── appsettings.json               # Local SQL Server connection example
│   ├── README.md
│   ├── AgriTechApp_Project_Documentation.docx
│   ├── Dao/                           # SQL queries and data persistence
│   ├── Entity/                        # Domain and report models
│   ├── Exception/                     # Application/business-rule exceptions
│   ├── Main/                          # Console menu and localization
│   ├── Service/                       # Validation and business rules
│   ├── Util/                          # Database connection setup
│   ├── Database/
│   │   ├── SQL/                       # Schema, sample data, reports, transactions
│   │   └── Screenshots/               # ER diagram and SQL execution evidence
│   ├── Menu Screenshots/              # Console and business-rule screenshots
│   └── CoverageReport/                # Generated HTML coverage report
└── AgriTechApp.Tests/
    ├── AgriTechApp.Tests.csproj
    ├── AgriTechDaoIntegrationTests.cs
    ├── MainModuleTests.cs
    └── UnitTest1.cs
```

The presentation file is at the repository root, one directory above this README: [AgriTech.pptx](https://github.com/user-attachments/files/36643418/AgriTech.pptx)


## Technology stack

| Area | Technology |
|---|---|
| Language | C# |
| Runtime and target framework | .NET 10 (`net10.0`) |
| Database | Microsoft SQL Server |
| Database language | T-SQL |
| Data access | ADO.NET with `Microsoft.Data.SqlClient` |
| Unit testing | NUnit |
| Mocking | Moq |
| Coverage collection | Coverlet collector |
| Application style | Layered console application |

The application uses `decimal` for financial amounts and quantities. Data access is performed through parameterized SQL queries.

## How the application works

A typical farm-to-market workflow is:

1. Register a farmer and one or more plots.
2. Register crops, buyers, and farm inputs.
3. Plan a crop cycle for a plot and crop.
4. Mark the cycle as sown.
5. Log input use and its cost.
6. Record the harvest.
7. List the harvested produce as one or more lots.
8. Record buyer sales and commission.
9. Review yield, financial, profitability, and market-price reports.

A crop cycle progresses through:

```text
Planned → Sown → Harvested → Sold
```

A cycle is marked **Sold** when all produce lots belonging to it have no available quantity.

## Console menu

| Option | Function |
|---:|---|
| 1 | Register farmer |
| 2 | Register plot |
| 3 | Register crop |
| 4 | Register buyer |
| 5 | Plan crop cycle |
| 6 | Mark cycle as sown |
| 7 | Log input usage |
| 8 | Record harvest |
| 9 | List produce lot |
| 10 | Record sale |
| 11 — R1 | Yield per acre |
| 12 — R2 | Cost versus revenue per crop cycle |
| 13 — R3 | Most profitable crops |
| 14 | Browse records and IDs |
| 15 | Register farm input |
| 16 | Market price insights |
| 17 | Switch English/Tamil |
| 0 | Exit |

## Reports

### R1 — Yield per acre

Groups harvested and sold crop cycles by crop and shows total yield and yield per acre. Crops are ordered from highest to lowest yield per acre.

<img width="540" height="185" alt="Screenshot 2026-12-21 120105" src="https://github.com/user-attachments/assets/c102034d-2adf-4db0-a918-aca53903eeed" />

### R2 — Cost versus revenue per crop cycle

Shows the crop-cycle ID and crop name, total input cost, and gross sales revenue. The underlying financial summary also calculates commission, net revenue, and profit.

<img width="543" height="281" alt="Screenshot 2026-12-21 153545" src="https://github.com/user-attachments/assets/57e9a0c9-9cb6-48ce-9239-ebf30743c015" />

### R3 — Most profitable crops

Groups crop cycles by crop and ranks **all crops** by total profit, highest to lowest. It displays each crop's total profit, total cost, gross revenue, and commission. Crops with zero or negative profit are included.

The project's profit calculation is:

```text
Profit = Gross sales revenue − Sales commission − Input costs
```

<img width="827" height="76" alt="Screenshot 2026-12-21 153654" src="https://github.com/user-attachments/assets/d5bb29a9-9cb0-4db7-98c0-89dccc25abb8" />


### Market Price Insights

Shows a quantity-weighted average sale price, highest sale price and its buyer, and total quantity sold for each crop with sales.

<img width="1231" height="185" alt="Screenshot 2026-12-21 120120" src="https://github.com/user-attachments/assets/3590c55f-61bf-4c45-8c01-333fe5cb0b8a" />


## Database design

The schema contains nine main tables:

- `Farmer`
- `Plot`
- `Crop`
- `CropCycle`
- `Input`
- `InputUsage`
- `ProduceLot`
- `Buyer`
- `Sale`

`InputUsage` links crop cycles and farm inputs, recording quantity used, usage date, and cost. The database uses primary and foreign keys, unique constraints, non-null constraints, and check constraints.

### SQL scripts

Run these scripts in order:

1. `Database/SQL/01_CreateTables.sql` — creates `AgriTechDB` if needed and creates the tables.
2. `Database/SQL/02_SampleData.sql` — inserts sample records when the Farmer table is empty.
3. `Database/SQL/03_ReportsAndTransactions.sql` — creates the crop-cycle financial view, demonstrates commit/rollback transactions, and runs the report queries.

Run these against a development or demo database. The third script includes a committed demonstration sale and a rollback demonstration.

## Business rules

- **BR1 — Crop-cycle overlap:** A plot cannot have overlapping planned or sown crop cycles. The expected harvest date is used as the planned cycle end date.
- **BR2 — Restricted input:** Restricted inputs cannot be used on or within 14 days before expected harvest. The exact 14-day boundary is disallowed.
- **BR3 — Harvest/listing quantity:** The total quantity listed in produce lots cannot exceed the recorded harvested quantity.
- **BR4 — Reserve price:** A sale price cannot be lower than the lot's reserve price.
- **Available quantity:** A sale cannot exceed the quantity remaining in the produce lot.
- **Input validation:** The service validates required text, IDs, numeric values, dates, and lifecycle state.

Sale recording is transactional: the application inserts the sale and updates lot availability together. If the operation fails, the transaction is rolled back.

## Screenshots and evidence

### Console menu and business rules

<img width="603" height="421" alt="Menu" src="https://github.com/user-attachments/assets/2ebccd7f-f654-4e64-ba2d-23cceacd3553" />


| Business rule | Screenshot |
|---|---|
| BR1 — Crop-cycle overlap | <img width="875" height="118" alt="BR1" src="https://github.com/user-attachments/assets/516e1e35-1bd7-48dd-9b83-ab9dcf2fc85b" />|
| BR2 — Restricted input timing | <img width="1083" height="148" alt="BR2" src="https://github.com/user-attachments/assets/10e9b05a-0382-48b2-a858-7a52f491a737" /> |
| BR3 — Harvest/listing quantity | <img width="887" height="105" alt="BR3" src="https://github.com/user-attachments/assets/7a18d33f-86e8-4c6d-ae29-c185e3563f53" />
 |
| BR4 — Sale reserve price | <img width="766" height="163" alt="BR4" src="https://github.com/user-attachments/assets/f2c9a5cf-3f64-46ba-81d5-5013e5e6e046" />
|

### Database evidence

<img width="1351" height="767" alt="AgriTech_ER_Diagram png" src="https://github.com/user-attachments/assets/0e736921-51da-46f1-8b34-13b9449e7afc" />

- Table creation evidence
  <img width="1917" height="1077" alt="01_CreateTables_Success png" src="https://github.com/user-attachments/assets/43f5697a-0375-4fd2-854e-e4eeefde5711" />

- Sample data evidence
  <img width="1915" height="1076" alt="02_SampleData_Success png" src="https://github.com/user-attachments/assets/62193d1c-1d3b-49f1-a4fb-1f76a94a7418" />

- Reports and transactions evidence
<img width="1918" height="1077" alt="03_ReportsAndTransactions_Success png" src="https://github.com/user-attachments/assets/802f8721-a8fb-4a7d-9a99-6abd4b9f8de7" />

## Requirements

- .NET 10 SDK
- Microsoft SQL Server
- A SQL Server connection with permission to create the project database
- `sqlcmd` or SQL Server Management Studio to run the setup scripts

## Setup and run

Open PowerShell and change to the `AgriTechApp` directory:

```powershell
Set-Location "path\to\AgriTech\AgriTechApp"
```

Create the database and load the sample data:

```powershell
sqlcmd -S localhost -E -C -i .\Database\SQL\01_CreateTables.sql
sqlcmd -S localhost -E -C -i .\Database\SQL\02_SampleData.sql
sqlcmd -S localhost -E -C -i .\Database\SQL\03_ReportsAndTransactions.sql
```

Restore, build, and run the application:

```powershell
dotnet restore .\AgriTechApp.slnx
dotnet build .\AgriTechApp.slnx
dotnet run --project .\AgriTechApp.csproj
```

The default connection string in `appsettings.json` uses local SQL Server with Windows authentication. To override it for your environment, set `AGRITECH_CONNECTION_STRING`:

```powershell
$env:AGRITECH_CONNECTION_STRING = "Server=localhost;Database=AgriTechDB;Trusted_Connection=True;TrustServerCertificate=True"
```

Do not commit passwords, production credentials, or other secrets.

Dates are entered as `yyyy-MM-dd`. Decimal values use `.` as the decimal separator.

## Tests

Run the test suite from the `AgriTechApp` directory:

```powershell
dotnet test .\AgriTechApp.slnx
```

The SQL integration tests require a SQL Server `master` connection that can create and drop databases. They create a uniquely named temporary database and remove it after the run; they do not use the application's `AgriTechDB`.

To run the integration tests along with the unit tests:

```powershell
$env:AGRITECH_TEST_CONNECTION_STRING = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Pooling=False"
dotnet test .\AgriTechApp.slnx
```

If the test connection variable is not set, database integration tests are skipped. Use a local test-only connection string, not production credentials.

## Coverage report

To collect fresh coverage data:

```powershell
dotnet test .\AgriTechApp.slnx --collect:"XPlat Code Coverage" --results-directory ".\CoverageReport\raw"
```

Generate the HTML report using the bundled ReportGenerator executable:

```powershell
$report = Get-ChildItem ".\CoverageReport\raw" -Filter "coverage.cobertura.xml" -Recurse |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

& ".\CoverageReport\.tools\reportgenerator.exe" `
    "-reports:$($report.FullName)" `
    "-targetdir:.\CoverageReport" `
    "-reporttypes:Html;TextSummary;CsvSummary" `
    "-title:AgriTech Code Coverage Report"

Start-Process ".\CoverageReport\index.html"
```

Regenerate the report before quoting coverage percentages; results depend on which tests ran and whether SQL integration tests were enabled.
<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/f8f2815e-7f25-43de-8ad3-2541cc2f74f1" />

## Project management (Jira)

The project was planned and delivered in three sprints using a Jira board.

| Sprint | Days | Goal |
|---|---|---|
| Sprint 1 | Days 1–3 | Database and domain model |
| Sprint 2 | Days 4–7 | Data access and business logic |
| Sprint 3 | Days 8–10 | Application, testing and delivery |

**Jira board:** <img width="1918" height="1078" alt="Screenshot 2026-12-19 092108" src="https://github.com/user-attachments/assets/4f120de9-a5fe-4001-94bd-a1d95087a840" />


### Board and sprint evidence

-SPRINT 1
<img width="1918" height="1078" alt="Screenshot 2026-12-19 092156" src="https://github.com/user-attachments/assets/8b03b43f-e360-4719-b349-b25334019e3d" />

-SPRINT 2
<img width="1918" height="1078" alt="Screenshot 2026-12-19 092205" src="https://github.com/user-attachments/assets/4f4e6d3d-f581-4fb9-a1eb-d84ead87b4a7" />

-SPRINT 3
<img width="1918" height="1078" alt="Screenshot 2026-12-19 092214" src="https://github.com/user-attachments/assets/f2b80b88-ffe4-4041-9ca2-7297ce07ca18" />

## Language support

Menu option **17** switches the console interface between English and Tamil. The language setting lasts for the current application session. Tamil glyphs and text shaping depend on the terminal's font and rendering support; on Windows, try Windows Terminal with **Nirmala UI** or **Latha** if Tamil text does not render clearly.

## Project documentation

The repository also contains a formal Word project report: `AgriTechApp_Project_Documentation.docx`. The PowerPoint presentation is stored at the repository root as `AgriTech.pptx`.

## Notes

- This is a console application, not a web or mobile application.
- SQL Server must be available for database-backed operations.
- Sample data is intended for demonstration and local testing.
- Add a license file and license name if you intend to publish or redistribute the project.
