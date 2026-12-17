namespace AgriTechApp.Entity;

public class ProduceLot
{
    private int _lotId;
    private int _cycleId;
    private decimal _quantityListed;
    private decimal _quantityAvailable;
    private decimal _reservePrice;
    private DateTime _lotDate;

    public ProduceLot() { }
    public ProduceLot(int lotId, int cycleId, decimal quantityListed, decimal quantityAvailable,
        decimal reservePrice, DateTime lotDate)
    {
        LotId = lotId;
        CycleId = cycleId;
        QuantityListed = quantityListed;
        QuantityAvailable = quantityAvailable;
        ReservePrice = reservePrice;
        LotDate = lotDate;
    }

    public int LotId { get => _lotId; set => _lotId = value; }
    public int CycleId { get => _cycleId; set => _cycleId = value; }
    public decimal QuantityListed { get => _quantityListed; set => _quantityListed = value; }
    public decimal QuantityAvailable { get => _quantityAvailable; set => _quantityAvailable = value; }
    public decimal ReservePrice { get => _reservePrice; set => _reservePrice = value; }
    public DateTime LotDate { get => _lotDate; set => _lotDate = value; }
}
