using AgriTechApp.Entity;

namespace AgriTechApp.Dao;

public interface IAgriTechDao
{
    int RegisterFarmer(Farmer farmer);
    int RegisterPlot(Plot plot);
    int RegisterCrop(Crop crop);
    int RegisterInput(FarmInput input);
    int RegisterBuyer(Buyer buyer);
    int CreateCropCycle(CropCycle cycle);
    bool HasOverlappingCycle(int plotId, DateTime startDate, DateTime endDate);
    CropCycle GetCropCycle(int cycleId);
    FarmInput GetInput(int inputId);
    void MarkCycleSown(int cycleId);
    int RecordInputUsage(InputUsage usage);
    void RecordHarvest(int cycleId, DateTime harvestDate, decimal quantity);
    int CreateProduceLot(ProduceLot lot);
    ProduceLot GetProduceLot(int lotId);
    decimal GetTotalListedQuantity(int cycleId);
    int RecordSale(Sale sale);
    IReadOnlyList<LookupRecord> GetFarmers();
    IReadOnlyList<LookupRecord> GetPlots();
    IReadOnlyList<LookupRecord> GetCrops();
    IReadOnlyList<LookupRecord> GetInputs();
    IReadOnlyList<LookupRecord> GetBuyers();
    IReadOnlyList<LookupRecord> GetCropCycles();
    IReadOnlyList<LookupRecord> GetProduceLots();
    IReadOnlyList<LookupRecord> GetInputUsages();
    IReadOnlyList<LookupRecord> GetSales();
    IReadOnlyList<YieldPerAcreReport> GetYieldPerAcreReport();
    IReadOnlyList<CropCycleFinancialSummary> GetCycleFinancialReport();
    IReadOnlyList<CropProfitReport> GetMostProfitableCropsReport();
    IReadOnlyList<MarketPriceInsightReport> GetMarketPriceInsightsReport();
}
