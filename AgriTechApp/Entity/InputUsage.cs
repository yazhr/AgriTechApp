namespace AgriTechApp.Entity;

public class InputUsage
{
    private int _usageId;
    private int _cycleId;
    private int _inputId;
    private decimal _quantity;
    private decimal _cost;
    private DateTime _usageDate;

    public InputUsage() { }
    public InputUsage(int usageId, int cycleId, int inputId, decimal quantity, decimal cost, DateTime usageDate)
    {
        UsageId = usageId;
        CycleId = cycleId;
        InputId = inputId;
        Quantity = quantity;
        Cost = cost;
        UsageDate = usageDate;
    }

    public int UsageId { get => _usageId; set => _usageId = value; }
    public int CycleId { get => _cycleId; set => _cycleId = value; }
    public int InputId { get => _inputId; set => _inputId = value; }
    public decimal Quantity { get => _quantity; set => _quantity = value; }
    public decimal Cost { get => _cost; set => _cost = value; }
    public DateTime UsageDate { get => _usageDate; set => _usageDate = value; }
}
