namespace AgriTechApp.Entity;

public class MarketPriceInsightReport
{
    public string CropName { get; set; } = string.Empty;
    public decimal AverageSalePrice { get; set; }
    public decimal HighestSalePrice { get; set; }
    public string HighestPriceBuyerName { get; set; } = string.Empty;
    public decimal TotalQuantitySold { get; set; }
}
