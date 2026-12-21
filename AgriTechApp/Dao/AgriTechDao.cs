using AgriTechApp.Entity;
using AgriTechApp.Exception;
using AgriTechApp.Util;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriTechApp.Dao;

public sealed class AgriTechDao : IAgriTechDao
{
    private static SqlConnection OpenConnection()
    {
        var connection = DatabaseConnection.CreateConnection();
        connection.Open();
        return connection;
    }

    public int RegisterFarmer(Farmer farmer) => InsertReturningId(
        "dbo.Farmer", "FarmerID",
        "INSERT INTO dbo.Farmer (FarmerID, FarmerName, Phone, Address) VALUES (@id, @name, @phone, @address);",
        ("@name", farmer.FarmerName), ("@phone", farmer.Phone), ("@address", farmer.Address));

    public int RegisterPlot(Plot plot) => InsertReturningId(
        "dbo.Plot", "PlotID",
        "INSERT INTO dbo.Plot (PlotID, FarmerID, PlotName, AreaInAcres, Location) VALUES (@id, @farmerId, @name, @area, @location);",
        ("@farmerId", plot.FarmerId), ("@name", plot.PlotName), ("@area", plot.AreaInAcres), ("@location", plot.Location));

    public int RegisterCrop(Crop crop) => InsertReturningId(
        "dbo.Crop", "CropID",
        "INSERT INTO dbo.Crop (CropID, CropName, CropType) VALUES (@id, @name, @type);",
        ("@name", crop.CropName), ("@type", crop.CropType));

    public int RegisterInput(FarmInput input) => InsertReturningId(
        "dbo.Input", "InputID",
        "INSERT INTO dbo.Input (InputID, InputName, InputType, IsRestricted) VALUES (@id, @name, @type, @restricted);",
        ("@name", input.InputName), ("@type", input.InputType), ("@restricted", input.IsRestricted));

    public int RegisterBuyer(Buyer buyer) => InsertReturningId(
        "dbo.Buyer", "BuyerID",
        "INSERT INTO dbo.Buyer (BuyerID, BuyerName, Phone, Address) VALUES (@id, @name, @phone, @address);",
        ("@name", buyer.BuyerName), ("@phone", buyer.Phone), ("@address", buyer.Address));

    public int CreateCropCycle(CropCycle cycle) => InsertReturningId(
        "dbo.CropCycle", "CycleID",
        "INSERT INTO dbo.CropCycle (CycleID, PlotID, CropID, StartDate, ExpectedHarvestDate, Status) VALUES (@id, @plotId, @cropId, @start, @harvest, 'Planned');",
        ("@plotId", cycle.PlotId), ("@cropId", cycle.CropId), ("@start", cycle.StartDate.Date), ("@harvest", cycle.ExpectedHarvestDate.Date));

    public bool HasOverlappingCycle(int plotId, DateTime startDate, DateTime endDate)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "SELECT COUNT(1) FROM dbo.CropCycle WHERE PlotID = @plotId AND Status IN ('Planned', 'Sown') AND @startDate <= ExpectedHarvestDate AND @endDate >= StartDate;",
            connection);
        command.Parameters.Add("@plotId", SqlDbType.Int).Value = plotId;
        command.Parameters.Add("@startDate", SqlDbType.Date).Value = startDate.Date;
        command.Parameters.Add("@endDate", SqlDbType.Date).Value = endDate.Date;
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public CropCycle GetCropCycle(int cycleId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "SELECT CycleID, PlotID, CropID, StartDate, ExpectedHarvestDate, ActualHarvestDate, HarvestedQuantity, Status FROM dbo.CropCycle WHERE CycleID = @cycleId;",
            connection);
        command.Parameters.Add("@cycleId", SqlDbType.Int).Value = cycleId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new RecordNotFoundException($"Crop cycle {cycleId} was not found.");
        }

        return new CropCycle(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetDateTime(3),
            reader.GetDateTime(4), reader.IsDBNull(5) ? null : reader.GetDateTime(5), reader.GetDecimal(6), reader.GetString(7));
    }

    public FarmInput GetInput(int inputId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "SELECT InputID, InputName, InputType, IsRestricted FROM dbo.Input WHERE InputID = @inputId;",
            connection);
        command.Parameters.Add("@inputId", SqlDbType.Int).Value = inputId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new RecordNotFoundException($"Input {inputId} was not found.");
        }

        return new FarmInput(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetBoolean(3));
    }

    public void MarkCycleSown(int cycleId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("UPDATE dbo.CropCycle SET Status = 'Sown' WHERE CycleID = @cycleId AND Status = 'Planned';", connection);
        command.Parameters.Add("@cycleId", SqlDbType.Int).Value = cycleId;
        if (command.ExecuteNonQuery() == 0)
        {
            _ = GetCropCycle(cycleId);
            throw new BusinessRuleException("Only a planned crop cycle can be marked as sown.");
        }
    }

    public int RecordInputUsage(InputUsage usage) => InsertReturningId(
        "dbo.InputUsage", "UsageID",
        "INSERT INTO dbo.InputUsage (UsageID, CycleID, InputID, Quantity, Cost, UsageDate) VALUES (@id, @cycleId, @inputId, @quantity, @cost, @usageDate);",
        ("@cycleId", usage.CycleId), ("@inputId", usage.InputId), ("@quantity", usage.Quantity), ("@cost", usage.Cost), ("@usageDate", usage.UsageDate.Date));

    public void RecordHarvest(int cycleId, DateTime harvestDate, decimal quantity)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "UPDATE dbo.CropCycle SET ActualHarvestDate = @harvestDate, HarvestedQuantity = @quantity, Status = 'Harvested' WHERE CycleID = @cycleId AND Status = 'Sown';",
            connection);
        command.Parameters.Add("@harvestDate", SqlDbType.Date).Value = harvestDate.Date;
        command.Parameters.Add("@quantity", SqlDbType.Decimal).Value = quantity;
        command.Parameters.Add("@cycleId", SqlDbType.Int).Value = cycleId;
        if (command.ExecuteNonQuery() == 0)
        {
            _ = GetCropCycle(cycleId);
            throw new BusinessRuleException("Only a sown crop cycle can be recorded as harvested.");
        }
    }

    public int CreateProduceLot(ProduceLot lot) => InsertReturningId(
        "dbo.ProduceLot", "LotID",
        "INSERT INTO dbo.ProduceLot (LotID, CycleID, QuantityListed, QuantityAvailable, ReservePrice, LotDate) VALUES (@id, @cycleId, @quantity, @quantity, @reservePrice, @lotDate);",
        ("@cycleId", lot.CycleId), ("@quantity", lot.QuantityListed), ("@reservePrice", lot.ReservePrice), ("@lotDate", lot.LotDate.Date));

    public ProduceLot GetProduceLot(int lotId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "SELECT LotID, CycleID, QuantityListed, QuantityAvailable, ReservePrice, LotDate FROM dbo.ProduceLot WHERE LotID = @lotId;",
            connection);
        command.Parameters.Add("@lotId", SqlDbType.Int).Value = lotId;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new RecordNotFoundException($"Produce lot {lotId} was not found.");
        }

        return new ProduceLot(reader.GetInt32(0), reader.GetInt32(1), reader.GetDecimal(2),
            reader.GetDecimal(3), reader.GetDecimal(4), reader.GetDateTime(5));
    }

    public decimal GetTotalListedQuantity(int cycleId)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT COALESCE(SUM(QuantityListed), 0) FROM dbo.ProduceLot WHERE CycleID = @cycleId;", connection);
        command.Parameters.Add("@cycleId", SqlDbType.Int).Value = cycleId;
        return Convert.ToDecimal(command.ExecuteScalar());
    }

    public int RecordSale(Sale sale)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            decimal available;
            decimal reservePrice;
            using (var check = new SqlCommand(
                "SELECT QuantityAvailable, ReservePrice FROM dbo.ProduceLot WITH (UPDLOCK, ROWLOCK) WHERE LotID = @lotId;",
                connection, transaction))
            {
                check.Parameters.Add("@lotId", SqlDbType.Int).Value = sale.LotId;
                using var reader = check.ExecuteReader();
                if (!reader.Read())
                {
                    throw new RecordNotFoundException($"Produce lot {sale.LotId} was not found.");
                }
                available = reader.GetDecimal(0);
                reservePrice = reader.GetDecimal(1);
            }

            if (sale.QuantitySold > available)
            {
                throw new InsufficientProduceException("Sale quantity exceeds the lot's available quantity.");
            }
            if (sale.SalePrice < reservePrice)
            {
                throw new SaleBelowReservePriceException("Sale price cannot be below the lot's reserve price.");
            }

            var saleId = InsertReturningId(
                connection,
                transaction,
                "dbo.Sale",
                "SaleID",
                "INSERT INTO dbo.Sale (SaleID, LotID, BuyerID, QuantitySold, SalePrice, CommissionRate, SaleDate) VALUES (@id, @lotId, @buyerId, @quantity, @price, @commission, @date);",
                ("@lotId", sale.LotId),
                ("@buyerId", sale.BuyerId),
                ("@quantity", sale.QuantitySold),
                ("@price", sale.SalePrice),
                ("@commission", sale.CommissionRate),
                ("@date", sale.SaleDate.Date));

            using (var update = new SqlCommand(
                "UPDATE dbo.ProduceLot SET QuantityAvailable = QuantityAvailable - @quantity WHERE LotID = @lotId; UPDATE dbo.CropCycle SET Status = 'Sold' WHERE CycleID = (SELECT CycleID FROM dbo.ProduceLot WHERE LotID = @lotId) AND NOT EXISTS (SELECT 1 FROM dbo.ProduceLot WHERE CycleID = (SELECT CycleID FROM dbo.ProduceLot WHERE LotID = @lotId) AND QuantityAvailable > 0);",
                connection, transaction))
            {
                update.Parameters.Add("@quantity", SqlDbType.Decimal).Value = sale.QuantitySold;
                update.Parameters.Add("@lotId", SqlDbType.Int).Value = sale.LotId;
                update.ExecuteNonQuery();
            }

            transaction.Commit();
            return saleId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<LookupRecord> GetFarmers() => QueryLookup(
        "SELECT FarmerID, FarmerName, CONCAT('Phone: ', Phone, ' | Address: ', Address) FROM dbo.Farmer ORDER BY FarmerID;");

    public IReadOnlyList<LookupRecord> GetPlots() => QueryLookup(
        "SELECT PlotID, PlotName, CONCAT('Farmer ID: ', FarmerID, ' | Acres: ', AreaInAcres, ' | Location: ', Location) FROM dbo.Plot ORDER BY PlotID;");

    public IReadOnlyList<LookupRecord> GetCrops() => QueryLookup(
        "SELECT CropID, CropName, CropType FROM dbo.Crop ORDER BY CropID;");

    public IReadOnlyList<LookupRecord> GetInputs() => QueryLookup(
        "SELECT InputID, InputName, CONCAT('Type: ', InputType, ' | Restricted: ', CASE WHEN IsRestricted = 1 THEN 'Yes' ELSE 'No' END) FROM dbo.Input ORDER BY InputID;");

    public IReadOnlyList<LookupRecord> GetBuyers() => QueryLookup(
        "SELECT BuyerID, BuyerName, CONCAT('Phone: ', Phone, ' | Address: ', Address) FROM dbo.Buyer ORDER BY BuyerID;");

    public IReadOnlyList<LookupRecord> GetCropCycles() => QueryLookup(
        "SELECT CC.CycleID, C.CropName, CONCAT('Plot ID: ', CC.PlotID, ' | Status: ', CC.Status, ' | Start: ', CONVERT(varchar(10), CC.StartDate, 23), ' | Expected harvest: ', CONVERT(varchar(10), CC.ExpectedHarvestDate, 23), ' | Harvested: ', CC.HarvestedQuantity) FROM dbo.CropCycle CC JOIN dbo.Crop C ON C.CropID = CC.CropID ORDER BY CC.CycleID;");

    public IReadOnlyList<LookupRecord> GetProduceLots() => QueryLookup(
        "SELECT PL.LotID, CONCAT('Cycle ', PL.CycleID, ' - ', C.CropName), CONCAT('Available: ', PL.QuantityAvailable, ' / ', PL.QuantityListed, ' | Reserve price: ', PL.ReservePrice) FROM dbo.ProduceLot PL JOIN dbo.CropCycle CC ON CC.CycleID = PL.CycleID JOIN dbo.Crop C ON C.CropID = CC.CropID ORDER BY PL.LotID;");

    public IReadOnlyList<LookupRecord> GetInputUsages() => QueryLookup(
        "SELECT IU.UsageID, CONCAT(I.InputName, ' on cycle ', IU.CycleID), CONCAT('Quantity: ', IU.Quantity, ' | Cost: ', IU.Cost, ' | Date: ', CONVERT(varchar(10), IU.UsageDate, 23)) FROM dbo.InputUsage IU JOIN dbo.Input I ON I.InputID = IU.InputID ORDER BY IU.UsageID;");

    public IReadOnlyList<LookupRecord> GetSales() => QueryLookup(
        "SELECT S.SaleID, CONCAT('Lot ', S.LotID, ' to ', B.BuyerName), CONCAT('Quantity: ', S.QuantitySold, ' | Price: ', S.SalePrice, ' | Commission: ', S.CommissionRate, '% | Date: ', CONVERT(varchar(10), S.SaleDate, 23)) FROM dbo.Sale S JOIN dbo.Buyer B ON B.BuyerID = S.BuyerID ORDER BY S.SaleID;");

    public IReadOnlyList<YieldPerAcreReport> GetYieldPerAcreReport()
    {
        const string sql = "SELECT C.CropName, SUM(CC.HarvestedQuantity) AS TotalYield, CAST(SUM(CC.HarvestedQuantity) / NULLIF(SUM(P.AreaInAcres), 0) AS DECIMAL(12,2)) AS YieldPerAcre FROM dbo.CropCycle CC JOIN dbo.Crop C ON C.CropID = CC.CropID JOIN dbo.Plot P ON P.PlotID = CC.PlotID WHERE CC.Status IN ('Harvested', 'Sold') GROUP BY C.CropName ORDER BY YieldPerAcre DESC;";
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var rows = new List<YieldPerAcreReport>();
        while (reader.Read())
        {
            rows.Add(new YieldPerAcreReport { CropName = reader.GetString(0), TotalYield = reader.GetDecimal(1), YieldPerAcre = reader.GetDecimal(2) });
        }
        return rows;
    }

    public IReadOnlyList<CropCycleFinancialSummary> GetCycleFinancialReport()
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("SELECT CycleID, CropName, TotalInputCost, GrossRevenue, TotalCommission FROM dbo.vw_CropCycleFinancialSummary ORDER BY CycleID;", connection);
        using var reader = command.ExecuteReader();
        var rows = new List<CropCycleFinancialSummary>();
        while (reader.Read())
        {
            rows.Add(new CropCycleFinancialSummary
            {
                CycleId = reader.GetInt32(0),
                CropName = reader.GetString(1),
                TotalInputCost = reader.GetDecimal(2),
                GrossRevenue = reader.GetDecimal(3),
                TotalCommission = reader.GetDecimal(4)
            });
        }
        return rows;
    }

    public IReadOnlyList<CropProfitReport> GetMostProfitableCropsReport()
    {
        const string sql = "SELECT CropName, SUM(TotalInputCost) AS TotalCost, SUM(GrossRevenue) AS TotalRevenue, SUM(TotalCommission) AS TotalCommission, SUM(Profit) AS TotalProfit FROM dbo.vw_CropCycleFinancialSummary GROUP BY CropName ORDER BY TotalProfit DESC;";
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var rows = new List<CropProfitReport>();
        while (reader.Read())
        {
            rows.Add(new CropProfitReport { CropName = reader.GetString(0), TotalCost = reader.GetDecimal(1), TotalRevenue = reader.GetDecimal(2), TotalCommission = reader.GetDecimal(3), TotalProfit = reader.GetDecimal(4) });
        }
        return rows;
    }

    public IReadOnlyList<MarketPriceInsightReport> GetMarketPriceInsightsReport()
    {
        const string sql = "WITH CropSales AS (SELECT C.CropName, S.SalePrice, S.QuantitySold, B.BuyerName, ROW_NUMBER() OVER (PARTITION BY C.CropID ORDER BY S.SalePrice DESC, S.SaleDate DESC, S.SaleID DESC) AS PriceRank FROM dbo.Sale S JOIN dbo.ProduceLot PL ON PL.LotID = S.LotID JOIN dbo.CropCycle CC ON CC.CycleID = PL.CycleID JOIN dbo.Crop C ON C.CropID = CC.CropID JOIN dbo.Buyer B ON B.BuyerID = S.BuyerID), CropPriceSummary AS (SELECT CropName, SUM(SalePrice * QuantitySold) / NULLIF(SUM(QuantitySold), 0) AS AverageSalePrice, MAX(SalePrice) AS HighestSalePrice, SUM(QuantitySold) AS TotalQuantitySold FROM CropSales GROUP BY CropName) SELECT CPS.CropName, CAST(CPS.AverageSalePrice AS DECIMAL(12,2)), CPS.HighestSalePrice, HighestSale.BuyerName, CPS.TotalQuantitySold FROM CropPriceSummary CPS JOIN CropSales HighestSale ON HighestSale.CropName = CPS.CropName AND HighestSale.PriceRank = 1 ORDER BY CPS.CropName;";
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var rows = new List<MarketPriceInsightReport>();
        while (reader.Read())
        {
            rows.Add(new MarketPriceInsightReport
            {
                CropName = reader.GetString(0),
                AverageSalePrice = reader.GetDecimal(1),
                HighestSalePrice = reader.GetDecimal(2),
                HighestPriceBuyerName = reader.GetString(3),
                TotalQuantitySold = reader.GetDecimal(4)
            });
        }
        return rows;
    }

    private static IReadOnlyList<LookupRecord> QueryLookup(string sql)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var rows = new List<LookupRecord>();
        while (reader.Read())
        {
            rows.Add(new LookupRecord
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Details = reader.GetString(2)
            });
        }
        return rows;
    }

    private static readonly IReadOnlyDictionary<string, string> IdentityColumns = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["dbo.Farmer"] = "FarmerID",
        ["dbo.Plot"] = "PlotID",
        ["dbo.Crop"] = "CropID",
        ["dbo.Input"] = "InputID",
        ["dbo.Buyer"] = "BuyerID",
        ["dbo.CropCycle"] = "CycleID",
        ["dbo.InputUsage"] = "UsageID",
        ["dbo.ProduceLot"] = "LotID",
        ["dbo.Sale"] = "SaleID"
    };

    private static int InsertReturningId(string tableName, string idColumn, string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            var id = InsertReturningId(connection, transaction, tableName, idColumn, sql, parameters);
            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static int InsertReturningId(
        SqlConnection connection,
        SqlTransaction transaction,
        string tableName,
        string idColumn,
        string sql,
        params (string Name, object Value)[] parameters)
    {
        if (!IdentityColumns.TryGetValue(tableName, out var expectedColumn) || !string.Equals(expectedColumn, idColumn, StringComparison.Ordinal))
        {
            throw new ArgumentException("The table and identity column are not supported.", nameof(tableName));
        }

        using var nextIdCommand = new SqlCommand(
            $"SELECT CONVERT(bigint, ISNULL(MAX([{idColumn}]), 0)) + 1 FROM {tableName} WITH (TABLOCKX, HOLDLOCK);",
            connection,
            transaction);
        var nextIdValue = Convert.ToInt64(nextIdCommand.ExecuteScalar());
        if (nextIdValue > int.MaxValue)
        {
            throw new InvalidOperationException($"No more {idColumn} values are available.");
        }

        var nextId = (int)nextIdValue;
        using (var enableIdentityInsert = new SqlCommand($"SET IDENTITY_INSERT {tableName} ON;", connection, transaction))
        {
            enableIdentityInsert.ExecuteNonQuery();
        }

        using (var command = new SqlCommand(sql, connection, transaction))
        {
            command.Parameters.Add("@id", SqlDbType.Int).Value = nextId;
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Name, parameter.Value);
            }
            command.ExecuteNonQuery();
        }

        using (var disableIdentityInsert = new SqlCommand($"SET IDENTITY_INSERT {tableName} OFF;", connection, transaction))
        {
            disableIdentityInsert.ExecuteNonQuery();
        }

        return nextId;
    }
}
