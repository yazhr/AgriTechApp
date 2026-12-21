using AgriTechApp.Entity;

namespace AgriTechApp.Service;

public static class CropCycleFinancialCalculator
{
    public static CropCycleFinancialSummary Calculate(
        int cycleId,
        string cropName,
        decimal totalInputCost,
        decimal grossRevenue,
        decimal totalCommission)
    {
        var netRevenue = grossRevenue - totalCommission;
        return new CropCycleFinancialSummary
        {
            CycleId = cycleId,
            CropName = cropName,
            TotalInputCost = totalInputCost,
            GrossRevenue = grossRevenue,
            TotalCommission = totalCommission,
            NetRevenue = netRevenue,
            Profit = netRevenue - totalInputCost
        };
    }
}
