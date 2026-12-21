# 🌱 AgriTech – Precision Farming & Farm-to-Market Platform

**From Seed to Sale – Smart Farming, Smarter Decisions.**

## 📌 Project Overview

AgriTech is a database-backed, layered C# 14 / .NET 10 console application that manages agricultural activities from farmer registration and crop planning to harvesting, sales, and profitability analysis using Microsoft SQL Server.

## 👥 Actors

- **Farmer:** Manages plots, crop cycles, input usage, harvests, and produce.
- **Administrator:** Manages records, buyers, sales, and agricultural reports.
- **Agronomist:** Reviews crop performance, input costs, yields, and profitability.

## 🛠️ Technology Stack

| Component | Technology |
|---|---|
| Language | C# 14 |
| Framework | .NET 10 |
| Application | Console Application |
| Database | Microsoft SQL Server |
| Connectivity | ADO.NET, Microsoft.Data.SqlClient |
| Testing | NUnit |
| Mocking | Moq |
| IDE | Visual Studio Community 2026 |
| Version Control | Git & GitHub |

## ✨ Key Features

- Farmer, plot, crop, buyer, and input registration.
- Crop cycle planning and lifecycle tracking.
- Farm input usage and expense monitoring.
- Harvest recording and produce lot management.
- Sales recording and inventory management.
- English and Tamil language support.
- Record browsing and agricultural reports.

## 📊 Reports & Market Insights

| Report | Functionality |
|---|---|
| R1 – Yield per Acre | Calculates crop productivity. |
| R2 – Cost vs Revenue | Analyses expenses, revenue, commission, and profit. |
| R3 – Most Profitable Crops | Identifies profitable crops. |
| Market Price Insights | Displays weighted average price, highest sale price, buyer, and quantity sold. |

## 🛡️ Business Rules

- Prevent overlapping crop cycles on the same plot.
- Restrict restricted-input usage within 14 days before expected harvest.
- Prevent produce quantities from exceeding harvested quantities.
- Enforce minimum reserve prices during sales.
- Prevent sales exceeding available inventory.
- Use SQL transactions to maintain consistent sales and inventory records.

## 🏗️ Architecture

**Main → Service → DAO → SQL Server**

The application follows layered architecture, separating user interaction, business logic, database operations, and domain entities.

## 📁 Project Structure

```text
AgriTechApp.slnx
│
├── AgriTechApp/
│   ├── Entity/
│   ├── Dao/
│   ├── Service/
│   ├── Exception/
│   ├── Util/
│   ├── Main/
│   ├── Database/
│   │   ├── SQL/
│   │   │   ├── 01_CreateTables.sql
│   │   │   ├── 02_SampleData.sql
│   │   │   └── 03_ReportsAndTransactions.sql
│   │   └── Screenshots/
│   ├── Menu Screenshots/
│   └── appsettings.json
│
├── AgriTechApp.Tests/
├── CoverageReport/
├── Presentation/
└── README.md
```

## 🗄️ Database Design

The SQL Server database contains nine entities:

1. Farmer
2. Plot
3. Crop
4. CropCycle
5. Input
6. InputUsage
7. ProduceLot
8. Buyer
9. Sale

The database uses primary keys, foreign keys, constraints, and relationships to maintain data integrity.

## ⚙️ Setup & Execution

**Prerequisites:** .NET 10 SDK, SQL Server, and Visual Studio.

**1. Restore dependencies**

```bash
dotnet restore AgriTechApp.slnx
```

**2. Execute SQL scripts** in SQL Server Management Studio in this order:

- `01_CreateTables.sql`
- `02_SampleData.sql`
- `03_ReportsAndTransactions.sql`

**3. Configure** the SQL Server connection string in `appsettings.json`.

**4. Build the application**

```bash
dotnet build AgriTechApp.slnx
```

**5. Run the application**

```bash
dotnet run --project AgriTechApp/AgriTechApp.csproj
```

## 🧪 Testing

The project uses NUnit and Moq for automated testing of service operations, business rules, and application behaviour.

Run tests:

```bash
dotnet test AgriTechApp.slnx
```

**Latest documented test result:** 29 passed, 0 failed.

Code coverage is generated using Coverlet with an HTML report.

## 📸 Project Evidence

- ER diagram and database execution screenshots.
- Console menu and business rule demonstrations.
- HTML code coverage report.
- Final project presentation.

## 🚀 Future Enhancements

- Weather forecast integration.
- Live agricultural market prices.
- Mobile application for farmers.
- Crop disease detection.
- Smart irrigation recommendations.

## 🎯 Project Goal

To bring farm management, crop production, inventory, sales, and financial insights together in one digital platform, helping farmers make better operational and business decisions.

**AgriTech – Growing Agriculture Through Technology! 🌾**
