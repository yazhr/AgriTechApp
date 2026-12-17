using AgriTechApp.Entity;

namespace AgriTechApp.Service;

public interface IAgriTechService
{
    int RegisterFarmer(Farmer farmer);
    int RegisterPlot(Plot plot);
    int RegisterCrop(Crop crop);
    int RegisterInput(FarmInput input);
    int RegisterBuyer(Buyer buyer);
    int PlanCropCycle(CropCycle cycle);
    void MarkCycleSown(int cycleId);
    int LogInputUsage(InputUsage usage);
    void RecordHarvest(int cycleId, DateTime harvestDate, decimal quantity);
    int ListProduce(ProduceLot lot);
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
