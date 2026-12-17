namespace AgriTechApp.Entity;

public class Plot
{
    private int _plotId;
    private int _farmerId;
    private string _plotName = string.Empty;
    private decimal _areaInAcres;
    private string _location = string.Empty;

    public Plot() { }
    public Plot(int plotId, int farmerId, string plotName, decimal areaInAcres, string location)
    {
        PlotId = plotId;
        FarmerId = farmerId;
        PlotName = plotName;
        AreaInAcres = areaInAcres;
        Location = location;
    }

    public int PlotId { get => _plotId; set => _plotId = value; }
    public int FarmerId { get => _farmerId; set => _farmerId = value; }
    public string PlotName { get => _plotName; set => _plotName = value; }
    public decimal AreaInAcres { get => _areaInAcres; set => _areaInAcres = value; }
    public string Location { get => _location; set => _location = value; }
}
