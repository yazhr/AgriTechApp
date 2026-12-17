namespace AgriTechApp.Entity;

public class YieldPerAcreReport
{
    public string CropName { get; set; } = string.Empty;
    public decimal TotalYield { get; set; }
    public decimal YieldPerAcre { get; set; }
}
