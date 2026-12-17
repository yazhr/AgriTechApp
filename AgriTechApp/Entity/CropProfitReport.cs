namespace AgriTechApp.Entity;

public class CropProfitReport
{
    public string CropName { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalCommission { get; set; }
    public decimal TotalProfit { get; set; }
}
