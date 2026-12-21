using AgriTechApp.Dao;
using AgriTechApp.Entity;
using AgriTechApp.Exception;

namespace AgriTechApp.Service;

public sealed class AgriTechService : IAgriTechService
{
    private readonly IAgriTechDao _dao;

    public AgriTechService(IAgriTechDao dao)
    {
        _dao = dao;
    }

    public int RegisterFarmer(Farmer farmer)
    {
        RequireText(farmer.FarmerName, nameof(farmer.FarmerName));
        RequireText(farmer.Phone, nameof(farmer.Phone));
        RequireText(farmer.Address, nameof(farmer.Address));
        return _dao.RegisterFarmer(farmer);
    }

    public int RegisterPlot(Plot plot)
    {
        RequireText(plot.PlotName, nameof(plot.PlotName));
        RequireText(plot.Location, nameof(plot.Location));
        if (plot.FarmerId <= 0 || plot.AreaInAcres <= 0)
        {
            throw new InputValidationException("Farmer ID and plot area must be positive.");
        }
        return _dao.RegisterPlot(plot);
    }

    public int RegisterCrop(Crop crop)
    {
        RequireText(crop.CropName, nameof(crop.CropName));
        RequireText(crop.CropType, nameof(crop.CropType));
        return _dao.RegisterCrop(crop);
    }

    public int RegisterInput(FarmInput input)
    {
        RequireText(input.InputName, nameof(input.InputName));
        RequireText(input.InputType, nameof(input.InputType));
        return _dao.RegisterInput(input);
    }

    public int RegisterBuyer(Buyer buyer)
    {
        RequireText(buyer.BuyerName, nameof(buyer.BuyerName));
        RequireText(buyer.Phone, nameof(buyer.Phone));
        RequireText(buyer.Address, nameof(buyer.Address));
        return _dao.RegisterBuyer(buyer);
    }

    public int PlanCropCycle(CropCycle cycle)
    {
        if (cycle.PlotId <= 0 || cycle.CropId <= 0 || cycle.StartDate.Date >= cycle.ExpectedHarvestDate.Date)
        {
            throw new InputValidationException("Select valid plot and crop IDs, and ensure the expected harvest is after the start date.");
        }
        if (_dao.HasOverlappingCycle(cycle.PlotId, cycle.StartDate, cycle.ExpectedHarvestDate))
        {
            throw new CropCycleOverlapException("This plot already has a crop cycle that overlaps those dates.");
        }
        return _dao.CreateCropCycle(cycle);
    }

    public void MarkCycleSown(int cycleId)
    {
        RequirePositiveId(cycleId, nameof(cycleId));
        _dao.MarkCycleSown(cycleId);
    }

    public int LogInputUsage(InputUsage usage)
    {
        RequirePositiveId(usage.CycleId, nameof(usage.CycleId));
        RequirePositiveId(usage.InputId, nameof(usage.InputId));
        if (usage.Quantity <= 0 || usage.Cost < 0)
        {
            throw new InputValidationException("Input quantity must be positive and cost cannot be negative.");
        }

        var cycle = _dao.GetCropCycle(usage.CycleId);
        var farmInput = _dao.GetInput(usage.InputId);
        if (cycle.Status != "Sown")
        {
            throw new BusinessRuleException("Inputs can only be logged for a crop cycle in the Sown stage.");
        }
        if (usage.UsageDate.Date < cycle.StartDate.Date || usage.UsageDate.Date > cycle.ExpectedHarvestDate.Date)
        {
            throw new InputValidationException("Input usage date must fall within the crop cycle.");
        }
        if (farmInput.IsRestricted && usage.UsageDate.Date >= cycle.ExpectedHarvestDate.Date.AddDays(-14))
        {
            throw new RestrictedInputException("A restricted input cannot be used within 14 days before expected harvest.");
        }
        return _dao.RecordInputUsage(usage);
    }

    public void RecordHarvest(int cycleId, DateTime harvestDate, decimal quantity)
    {
        RequirePositiveId(cycleId, nameof(cycleId));
        if (quantity <= 0)
        {
            throw new InputValidationException("Harvest quantity must be greater than zero.");
        }
        var cycle = _dao.GetCropCycle(cycleId);
        if (cycle.Status != "Sown")
        {
            throw new BusinessRuleException("Only a sown crop cycle can be harvested.");
        }
        if (harvestDate.Date < cycle.StartDate.Date)
        {
            throw new InputValidationException("Harvest date cannot be before the cycle start date.");
        }
        _dao.RecordHarvest(cycleId, harvestDate, quantity);
    }

    public int ListProduce(ProduceLot lot)
    {
        RequirePositiveId(lot.CycleId, nameof(lot.CycleId));
        if (lot.QuantityListed <= 0 || lot.ReservePrice < 0)
        {
            throw new InputValidationException("Lot quantity must be positive and reserve price cannot be negative.");
        }
        var cycle = _dao.GetCropCycle(lot.CycleId);
        if (cycle.Status != "Harvested")
        {
            throw new BusinessRuleException("Produce can only be listed after harvest.");
        }
        if (_dao.GetTotalListedQuantity(lot.CycleId) + lot.QuantityListed > cycle.HarvestedQuantity)
        {
            throw new ProduceExceedsHarvestException("The total quantity listed cannot exceed the quantity harvested.");
        }
        return _dao.CreateProduceLot(lot);
    }

    public int RecordSale(Sale sale)
    {
        RequirePositiveId(sale.LotId, nameof(sale.LotId));
        RequirePositiveId(sale.BuyerId, nameof(sale.BuyerId));
        if (sale.QuantitySold <= 0 || sale.SalePrice < 0 || sale.CommissionRate is < 0 or > 100)
        {
            throw new InputValidationException("Sale quantity must be positive, price non-negative, and commission between 0 and 100 percent.");
        }

        var lot = _dao.GetProduceLot(sale.LotId);
        if (sale.QuantitySold > lot.QuantityAvailable)
        {
            throw new InsufficientProduceException("Sale quantity exceeds the lot's available quantity.");
        }
        if (sale.SalePrice < lot.ReservePrice)
        {
            throw new SaleBelowReservePriceException("Sale price cannot be below the lot's reserve price.");
        }

        return _dao.RecordSale(sale);
    }

    public IReadOnlyList<LookupRecord> GetFarmers() => _dao.GetFarmers();
    public IReadOnlyList<LookupRecord> GetPlots() => _dao.GetPlots();
    public IReadOnlyList<LookupRecord> GetCrops() => _dao.GetCrops();
    public IReadOnlyList<LookupRecord> GetInputs() => _dao.GetInputs();
    public IReadOnlyList<LookupRecord> GetBuyers() => _dao.GetBuyers();
    public IReadOnlyList<LookupRecord> GetCropCycles() => _dao.GetCropCycles();
    public IReadOnlyList<LookupRecord> GetProduceLots() => _dao.GetProduceLots();
    public IReadOnlyList<LookupRecord> GetInputUsages() => _dao.GetInputUsages();
    public IReadOnlyList<LookupRecord> GetSales() => _dao.GetSales();

    public IReadOnlyList<YieldPerAcreReport> GetYieldPerAcreReport() => _dao.GetYieldPerAcreReport();

    public IReadOnlyList<CropCycleFinancialSummary> GetCycleFinancialReport() =>
        _dao.GetCycleFinancialReport()
            .Select(summary => CropCycleFinancialCalculator.Calculate(
                summary.CycleId,
                summary.CropName,
                summary.TotalInputCost,
                summary.GrossRevenue,
                summary.TotalCommission))
            .ToList();

    public IReadOnlyList<CropProfitReport> GetMostProfitableCropsReport() => _dao.GetMostProfitableCropsReport();
    public IReadOnlyList<MarketPriceInsightReport> GetMarketPriceInsightsReport() => _dao.GetMarketPriceInsightsReport();

    private static void RequireText(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InputValidationException($"{name} cannot be empty.");
        }
    }

    private static void RequirePositiveId(int value, string name)
    {
        if (value <= 0)
        {
            throw new InputValidationException($"{name} must be a positive number.");
        }
    }
}
