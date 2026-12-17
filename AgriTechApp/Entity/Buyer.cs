namespace AgriTechApp.Entity;

public class Buyer
{
    private int _buyerId;
    private string _buyerName = string.Empty;
    private string _phone = string.Empty;
    private string _address = string.Empty;

    public Buyer() { }
    public Buyer(int buyerId, string buyerName, string phone, string address)
    {
        BuyerId = buyerId;
        BuyerName = buyerName;
        Phone = phone;
        Address = address;
    }

    public int BuyerId { get => _buyerId; set => _buyerId = value; }
    public string BuyerName { get => _buyerName; set => _buyerName = value; }
    public string Phone { get => _phone; set => _phone = value; }
    public string Address { get => _address; set => _address = value; }
}
