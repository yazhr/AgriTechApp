using System.Data;
using System.Text.RegularExpressions;
using AgriTechApp.Dao;
using AgriTechApp.Entity;
using AgriTechApp.Exception;
using AgriTechApp.Service;
using AgriTechApp.Util;
using Microsoft.Data.SqlClient;

namespace AgriTechApp.Tests;

[NonParallelizable]
public sealed class AgriTechDaoIntegrationTests
{
    private static readonly string[] ClearTableStatements =
    [
        "DELETE FROM dbo.Sale;",
        "DELETE FROM dbo.ProduceLot;",
        "DELETE FROM dbo.InputUsage;",
        "DELETE FROM dbo.CropCycle;",
        "DELETE FROM dbo.Input;",
        "DELETE FROM dbo.Buyer;",
        "DELETE FROM dbo.Crop;",
        "DELETE FROM dbo.Plot;",
        "DELETE FROM dbo.Farmer;"
    ];

    private readonly AgriTechDao _dao = new();
    private string? _originalApplicationConnectionString;
    private string? _databaseName;
    private string? _testConnectionString;
    private string? _masterConnectionString;

    [OneTimeSetUp]
    public void CreateIsolatedDatabase()
    {
        var configuredAdminConnection = Environment.GetEnvironmentVariable("AGRITECH_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(configuredAdminConnection))
        {
            Assert.Ignore("Set AGRITECH_TEST_CONNECTION_STRING to a SQL Server master connection string to run isolated DAO integration tests.");
        }

        var masterBuilder = new SqlConnectionStringBuilder(configuredAdminConnection)
        {
            InitialCatalog = "master",
            Pooling = false
        };
        _masterConnectionString = masterBuilder.ConnectionString;
        _databaseName = $"AgriTechCoverage_{Guid.NewGuid():N}";
        _originalApplicationConnectionString = Environment.GetEnvironmentVariable("AGRITECH_CONNECTION_STRING");

        using (var master = new SqlConnection(_masterConnectionString))
        {
            master.Open();
            using var createDatabase = new SqlCommand($"CREATE DATABASE [{_databaseName}];", master);
            createDatabase.ExecuteNonQuery();
        }

        var testBuilder = new SqlConnectionStringBuilder(_masterConnectionString)
        {
            InitialCatalog = _databaseName,
            Pooling = false
        };
        _testConnectionString = testBuilder.ConnectionString;
        Environment.SetEnvironmentVariable("AGRITECH_CONNECTION_STRING", _testConnectionString);

        ApplySqlFile(Path.Combine(AppContext.BaseDirectory, "TestData", "01_CreateTables.sql"), replaceDatabaseName: true);
        ApplyReportView();
    }

    [OneTimeTearDown]
    public void DropIsolatedDatabase()
    {
        Environment.SetEnvironmentVariable("AGRITECH_CONNECTION_STRING", _originalApplicationConnectionString);
        if (_databaseName is null || _masterConnectionString is null)
        {
            return;
        }

        using var master = new SqlConnection(_masterConnectionString);
        master.Open();
        using var dropDatabase = new SqlCommand(
            $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_databaseName}];",
            master);
        dropDatabase.ExecuteNonQuery();
    }

    [SetUp]
    public void ClearDatabase()
    {
        using var connection = OpenTestConnection();
        foreach (var statement in ClearTableStatements)
        {
            using var command = new SqlCommand(statement, connection);
            command.ExecuteNonQuery();
        }
    }

    [Test]
    public void CreateConnectionUsesTestConnectionString()
    {
        using var connection = DatabaseConnection.CreateConnection();

        Assert.Multiple(() =>
        {
            Assert.That(connection.DataSource, Is.EqualTo(new SqlConnectionStringBuilder(_testConnectionString).DataSource));
            Assert.That(connection.Database, Is.EqualTo(_databaseName));
        });
    }

    [Test]
    public void CreateConnectionLoadsConfiguredAppSettingsWhenEnvironmentOverrideIsMissing()
    {
        var previousConnectionString = Environment.GetEnvironmentVariable("AGRITECH_CONNECTION_STRING");
        try
        {
            Environment.SetEnvironmentVariable("AGRITECH_CONNECTION_STRING", null);
            using var connection = DatabaseConnection.CreateConnection();

            Assert.That(connection.Database, Is.EqualTo("AgriTechDB"));
        }
        finally
        {
            Environment.SetEnvironmentVariable("AGRITECH_CONNECTION_STRING", previousConnectionString);
        }
    }

    [Test]
    public void RegistrationMethodsAllocateIdsAndLookupQueriesReturnRows()
    {
        var farmerId = _dao.RegisterFarmer(new Farmer(0, "Test Farmer", "5551001", "Pollachi"));
        var plotId = _dao.RegisterPlot(new Plot(0, farmerId, "North Field", 2.5m, "Pollachi"));
        var cropId = _dao.RegisterCrop(new Crop(0, "Tomato", "Vegetable"));
        var inputId = _dao.RegisterInput(new FarmInput(0, "Compost", "Fertilizer", false));
        var buyerId = _dao.RegisterBuyer(new Buyer(0, "Fresh Mart", "5552001", "Coimbatore"));
        var cycleId = _dao.CreateCropCycle(new CropCycle(0, plotId, cropId,
            new DateTime(2026, 1, 1), new DateTime(2026, 3, 1), null, 0, "Planned"));
        _dao.MarkCycleSown(cycleId);
        var usageId = _dao.RecordInputUsage(new InputUsage(0, cycleId, inputId, 5, 25, new DateTime(2026, 2, 1)));
        _dao.RecordHarvest(cycleId, new DateTime(2026, 3, 1), 100);
        var lotId = _dao.CreateProduceLot(new ProduceLot(0, cycleId, 100, 100, 10, new DateTime(2026, 3, 2)));
        var saleId = _dao.RecordSale(new Sale(0, lotId, buyerId, 10, 15, 2, new DateTime(2026, 3, 3)));

        Assert.Multiple(() =>
        {
            Assert.That(farmerId, Is.Positive);
            Assert.That(plotId, Is.Positive);
            Assert.That(cropId, Is.Positive);
            Assert.That(inputId, Is.Positive);
            Assert.That(buyerId, Is.Positive);
            Assert.That(cycleId, Is.Positive);
            Assert.That(usageId, Is.Positive);
            Assert.That(lotId, Is.Positive);
            Assert.That(saleId, Is.Positive);
            Assert.That(_dao.GetFarmers(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetPlots(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetCrops(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetInputs(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetBuyers(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetCropCycles(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetProduceLots(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetInputUsages(), Has.Count.EqualTo(1));
            Assert.That(_dao.GetSales(), Has.Count.EqualTo(1));
        });
    }

    [Test]
    public void CropCycleAndInputOperationsReturnEntitiesAndRejectMissingOrInvalidStates()
    {
        var farm = SeedFarm();
        Assert.That(_dao.HasOverlappingCycle(farm.PlotId, new DateTime(2026, 1, 1), new DateTime(2026, 3, 1)), Is.False);
        var cycleId = SeedCycle(farm, "Planned", 100);
        Assert.That(_dao.HasOverlappingCycle(farm.PlotId, new DateTime(2026, 2, 1), new DateTime(2026, 4, 1)), Is.True);
        Assert.That(_dao.HasOverlappingCycle(farm.PlotId, new DateTime(2026, 4, 2), new DateTime(2026, 5, 1)), Is.False);

        var cycle = _dao.GetCropCycle(cycleId);
        Assert.That(cycle.Status, Is.EqualTo("Planned"));
        var inputId = _dao.RegisterInput(new FarmInput(0, "Organic Feed", "Fertilizer", false));
        Assert.That(_dao.GetInput(inputId).InputName, Is.EqualTo("Organic Feed"));
        Assert.Throws<RecordNotFoundException>(() => _dao.GetCropCycle(int.MaxValue));
        Assert.Throws<RecordNotFoundException>(() => _dao.GetInput(int.MaxValue));

        _dao.MarkCycleSown(cycleId);
        Assert.That(_dao.GetCropCycle(cycleId).Status, Is.EqualTo("Sown"));
        _dao.RecordInputUsage(new InputUsage(0, cycleId, inputId, 2, 15, new DateTime(2026, 2, 1)));
        Assert.Throws<BusinessRuleException>(() => _dao.MarkCycleSown(cycleId));
        Assert.Throws<RecordNotFoundException>(() => _dao.MarkCycleSown(int.MaxValue));

        _dao.RecordHarvest(cycleId, new DateTime(2026, 3, 1), 100);
        var harvested = _dao.GetCropCycle(cycleId);
        Assert.Multiple(() =>
        {
            Assert.That(harvested.Status, Is.EqualTo("Harvested"));
            Assert.That(harvested.HarvestedQuantity, Is.EqualTo(100));
        });
        Assert.Throws<BusinessRuleException>(() => _dao.RecordHarvest(cycleId, new DateTime(2026, 3, 2), 90));
        Assert.Throws<RecordNotFoundException>(() => _dao.RecordHarvest(int.MaxValue, DateTime.Today, 1));
    }

    [Test]
    public void ProduceLotLookupAndTotalsHandleExistingAndMissingLots()
    {
        var farm = SeedFarm();
        var cycleId = SeedCycle(farm, "Harvested", 100);

        Assert.That(_dao.GetTotalListedQuantity(cycleId), Is.Zero);
        var lotId = _dao.CreateProduceLot(new ProduceLot(0, cycleId, 70, 70, 12, new DateTime(2026, 3, 2)));
        var lot = _dao.GetProduceLot(lotId);

        Assert.Multiple(() =>
        {
            Assert.That(lot.QuantityListed, Is.EqualTo(70));
            Assert.That(lot.QuantityAvailable, Is.EqualTo(70));
            Assert.That(lot.ReservePrice, Is.EqualTo(12));
            Assert.That(_dao.GetTotalListedQuantity(cycleId), Is.EqualTo(70));
        });
        Assert.Throws<RecordNotFoundException>(() => _dao.GetProduceLot(int.MaxValue));
    }

    [Test]
    public void SaleTransactionChecksRulesUpdatesInventoryAndRollsBackFailures()
    {
        var farm = SeedFarm();
        var cycleId = SeedCycle(farm, "Harvested", 100);
        var lotId = _dao.CreateProduceLot(new ProduceLot(0, cycleId, 20, 20, 10, new DateTime(2026, 3, 2)));

        Assert.Throws<InsufficientProduceException>(() =>
            _dao.RecordSale(new Sale(0, lotId, farm.BuyerId, 21, 15, 2, new DateTime(2026, 3, 3))));
        Assert.Throws<SaleBelowReservePriceException>(() =>
            _dao.RecordSale(new Sale(0, lotId, farm.BuyerId, 5, 9, 2, new DateTime(2026, 3, 3))));
        Assert.Throws<RecordNotFoundException>(() =>
            _dao.RecordSale(new Sale(0, int.MaxValue, farm.BuyerId, 1, 15, 2, new DateTime(2026, 3, 3))));
        Assert.Throws<SqlException>(() =>
            _dao.RecordSale(new Sale(0, lotId, int.MaxValue, 1, 15, 2, new DateTime(2026, 3, 3))));
        Assert.That(_dao.GetProduceLot(lotId).QuantityAvailable, Is.EqualTo(20));
        Assert.That(_dao.GetSales(), Is.Empty);

        var firstSaleId = _dao.RecordSale(new Sale(0, lotId, farm.BuyerId, 10, 10, 2, new DateTime(2026, 3, 4)));
        Assert.That(_dao.GetProduceLot(lotId).QuantityAvailable, Is.EqualTo(10));
        Assert.That(_dao.GetCropCycle(cycleId).Status, Is.EqualTo("Harvested"));
        var finalSaleId = _dao.RecordSale(new Sale(0, lotId, farm.BuyerId, 10, 15, 2, new DateTime(2026, 3, 5)));

        Assert.Multiple(() =>
        {
            Assert.That(firstSaleId, Is.Positive);
            Assert.That(finalSaleId, Is.GreaterThan(firstSaleId));
            Assert.That(_dao.GetProduceLot(lotId).QuantityAvailable, Is.Zero);
            Assert.That(_dao.GetCropCycle(cycleId).Status, Is.EqualTo("Sold"));
            Assert.That(_dao.GetSales(), Has.Count.EqualTo(2));
        });
    }

    [Test]
    public void ReportsCalculateYieldCycleProfitAndMarketPriceInsights()
    {
        var farm = SeedFarm(area: 2);
        var cycleId = SeedCycle(farm, "Harvested", 100);
        var inputId = _dao.RegisterInput(new FarmInput(0, "Compost", "Fertilizer", false));
        _dao.RecordInputUsage(new InputUsage(0, cycleId, inputId, 5, 40, new DateTime(2026, 2, 1)));
        var lotId = _dao.CreateProduceLot(new ProduceLot(0, cycleId, 100, 100, 10, new DateTime(2026, 3, 2)));
        _dao.RecordSale(new Sale(0, lotId, farm.BuyerId, 10, 20, 10, new DateTime(2026, 3, 3)));
        _dao.RecordSale(new Sale(0, lotId, farm.BuyerId, 10, 30, 10, new DateTime(2026, 3, 4)));

        var yield = _dao.GetYieldPerAcreReport().Single();
        var cycle = _dao.GetCycleFinancialReport().Single();
        var profit = _dao.GetMostProfitableCropsReport().Single();
        var market = _dao.GetMarketPriceInsightsReport().Single();

        Assert.Multiple(() =>
        {
            Assert.That(yield.CropName, Is.EqualTo("Tomato"));
            Assert.That(yield.TotalYield, Is.EqualTo(100));
            Assert.That(yield.YieldPerAcre, Is.EqualTo(50));
            Assert.That(cycle.TotalInputCost, Is.EqualTo(40));
            Assert.That(cycle.GrossRevenue, Is.EqualTo(500));
            Assert.That(cycle.TotalCommission, Is.EqualTo(50));
            Assert.That(profit.TotalProfit, Is.EqualTo(410));
            Assert.That(market.AverageSalePrice, Is.EqualTo(25));
            Assert.That(market.HighestSalePrice, Is.EqualTo(30));
            Assert.That(market.HighestPriceBuyerName, Is.EqualTo("Fresh Mart"));
            Assert.That(market.TotalQuantitySold, Is.EqualTo(20));
        });
    }

    [Test]
    public void ReportsReturnEmptyRowsWhenThereIsNoData()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_dao.GetFarmers(), Is.Empty);
            Assert.That(_dao.GetPlots(), Is.Empty);
            Assert.That(_dao.GetCrops(), Is.Empty);
            Assert.That(_dao.GetInputs(), Is.Empty);
            Assert.That(_dao.GetBuyers(), Is.Empty);
            Assert.That(_dao.GetCropCycles(), Is.Empty);
            Assert.That(_dao.GetProduceLots(), Is.Empty);
            Assert.That(_dao.GetInputUsages(), Is.Empty);
            Assert.That(_dao.GetSales(), Is.Empty);
            Assert.That(_dao.GetYieldPerAcreReport(), Is.Empty);
            Assert.That(_dao.GetCycleFinancialReport(), Is.Empty);
            Assert.That(_dao.GetMostProfitableCropsReport(), Is.Empty);
            Assert.That(_dao.GetMarketPriceInsightsReport(), Is.Empty);
        });
    }

    [Test]
    public void InsertFailureRollsBackAndNextInsertSucceeds()
    {
        _dao.RegisterCrop(new Crop(0, "Tomato", "Vegetable"));

        Assert.Throws<SqlException>(() => _dao.RegisterCrop(new Crop(0, "Tomato", "Fruit")));

        Assert.That(_dao.RegisterCrop(new Crop(0, "Maize", "Cereal")), Is.Positive);
        Assert.That(_dao.GetCrops(), Has.Count.EqualTo(2));
    }

    private FarmIds SeedFarm(decimal area = 2.5m)
    {
        var farmerId = ExecuteInsert("INSERT dbo.Farmer (FarmerName, Phone, Address) OUTPUT INSERTED.FarmerID VALUES ('Integration Farmer', '5553001', 'Pollachi');");
        var plotId = ExecuteInsert($"INSERT dbo.Plot (FarmerID, PlotName, AreaInAcres, Location) OUTPUT INSERTED.PlotID VALUES ({farmerId}, 'Integration Plot', {area.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 'Pollachi');");
        var cropId = ExecuteInsert("INSERT dbo.Crop (CropName, CropType) OUTPUT INSERTED.CropID VALUES ('Tomato', 'Vegetable');");
        var buyerId = ExecuteInsert("INSERT dbo.Buyer (BuyerName, Phone, Address) OUTPUT INSERTED.BuyerID VALUES ('Fresh Mart', '5553002', 'Coimbatore');");
        return new FarmIds(farmerId, plotId, cropId, buyerId);
    }

    private int SeedCycle(FarmIds farm, string status, decimal harvestedQuantity)
    {
        var actualHarvest = status is "Harvested" or "Sold" ? "'2026-03-01'" : "NULL";
        return ExecuteInsert($"INSERT dbo.CropCycle (PlotID, CropID, StartDate, ExpectedHarvestDate, ActualHarvestDate, HarvestedQuantity, Status) OUTPUT INSERTED.CycleID VALUES ({farm.PlotId}, {farm.CropId}, '2026-01-01', '2026-03-01', {actualHarvest}, {harvestedQuantity}, '{status}');");
    }

    private static int ExecuteInsert(string sql)
    {
        using var connection = OpenTestConnection();
        using var command = new SqlCommand(sql, connection);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static SqlConnection OpenTestConnection()
    {
        var connectionString = Environment.GetEnvironmentVariable("AGRITECH_CONNECTION_STRING")
            ?? throw new InvalidOperationException("The isolated AgriTech test connection is not configured.");
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    private void ApplySqlFile(string path, bool replaceDatabaseName)
    {
        var script = File.ReadAllText(path);
        if (replaceDatabaseName)
        {
            script = script.Replace("AgriTechDB", _databaseName, StringComparison.Ordinal);
        }

        foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(batch))
            {
                continue;
            }
            using var connection = OpenTestConnection();
            using var command = new SqlCommand(batch, connection);
            command.ExecuteNonQuery();
        }
    }

    private void ApplyReportView()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "03_ReportsAndTransactions.sql");
        var script = File.ReadAllText(path).Replace("AgriTechDB", _databaseName, StringComparison.Ordinal);
        var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        foreach (var batch in batches.Take(2))
        {
            if (string.IsNullOrWhiteSpace(batch))
            {
                continue;
            }
            using var connection = OpenTestConnection();
            using var command = new SqlCommand(batch, connection);
            command.ExecuteNonQuery();
        }
    }

    private sealed record FarmIds(int FarmerId, int PlotId, int CropId, int BuyerId);
}
