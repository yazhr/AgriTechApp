namespace AgriTechApp.Entity;

public class Farmer
{
    private int _farmerId;
    private string _farmerName = string.Empty;
    private string _phone = string.Empty;
    private string _address = string.Empty;

    public Farmer() { }
    public Farmer(int farmerId, string farmerName, string phone, string address)
    {
        FarmerId = farmerId;
        FarmerName = farmerName;
        Phone = phone;
        Address = address;
    }

    public int FarmerId { get => _farmerId; set => _farmerId = value; }
    public string FarmerName { get => _farmerName; set => _farmerName = value; }
    public string Phone { get => _phone; set => _phone = value; }
    public string Address { get => _address; set => _address = value; }
}
