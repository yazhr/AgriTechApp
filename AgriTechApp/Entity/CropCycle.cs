namespace AgriTechApp.Entity;

public class CropCycle
{
    private int _cycleId;
    private int _plotId;
    private int _cropId;
    private DateTime _startDate;
    private DateTime _expectedHarvestDate;
    private DateTime? _actualHarvestDate;
    private decimal _harvestedQuantity;
    private string _status = "Planned";

    public CropCycle() { }
    public CropCycle(int cycleId, int plotId, int cropId, DateTime startDate, DateTime expectedHarvestDate,
        DateTime? actualHarvestDate, decimal harvestedQuantity, string status)
    {
        CycleId = cycleId;
        PlotId = plotId;
        CropId = cropId;
        StartDate = startDate;
        ExpectedHarvestDate = expectedHarvestDate;
        ActualHarvestDate = actualHarvestDate;
        HarvestedQuantity = harvestedQuantity;
        Status = status;
    }

    public int CycleId { get => _cycleId; set => _cycleId = value; }
    public int PlotId { get => _plotId; set => _plotId = value; }
    public int CropId { get => _cropId; set => _cropId = value; }
    public DateTime StartDate { get => _startDate; set => _startDate = value; }
    public DateTime ExpectedHarvestDate { get => _expectedHarvestDate; set => _expectedHarvestDate = value; }
    public DateTime? ActualHarvestDate { get => _actualHarvestDate; set => _actualHarvestDate = value; }
    public decimal HarvestedQuantity { get => _harvestedQuantity; set => _harvestedQuantity = value; }
    public string Status { get => _status; set => _status = value; }
}
