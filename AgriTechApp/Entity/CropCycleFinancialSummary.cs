namespace AgriTechApp.Entity;

public class CropCycleFinancialSummary
{
    public int CycleId { get; set; }
    public string CropName { get; set; } = string.Empty;
    public decimal TotalInputCost { get; set; }
    public decimal GrossRevenue { get; set; }
    public decimal TotalCommission { get; set; }
    public decimal NetRevenue { get; set; }
    public decimal Profit { get; set; }
}
