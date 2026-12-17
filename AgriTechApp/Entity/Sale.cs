namespace AgriTechApp.Entity;

public class Sale
{
    private int _saleId;
    private int _lotId;
    private int _buyerId;
    private decimal _quantitySold;
    private decimal _salePrice;
    private decimal _commissionRate;
    private DateTime _saleDate;

    public Sale() { }
    public Sale(int saleId, int lotId, int buyerId, decimal quantitySold, decimal salePrice,
        decimal commissionRate, DateTime saleDate)
    {
        SaleId = saleId;
        LotId = lotId;
        BuyerId = buyerId;
        QuantitySold = quantitySold;
        SalePrice = salePrice;
        CommissionRate = commissionRate;
        SaleDate = saleDate;
    }

    public int SaleId { get => _saleId; set => _saleId = value; }
    public int LotId { get => _lotId; set => _lotId = value; }
    public int BuyerId { get => _buyerId; set => _buyerId = value; }
    public decimal QuantitySold { get => _quantitySold; set => _quantitySold = value; }
    public decimal SalePrice { get => _salePrice; set => _salePrice = value; }
    public decimal CommissionRate { get => _commissionRate; set => _commissionRate = value; }
    public DateTime SaleDate { get => _saleDate; set => _saleDate = value; }
}
