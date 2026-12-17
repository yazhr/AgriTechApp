namespace AgriTechApp.Entity;

public class Crop
{
    private int _cropId;
    private string _cropName = string.Empty;
    private string _cropType = string.Empty;

    public Crop() { }
    public Crop(int cropId, string cropName, string cropType)
    {
        CropId = cropId;
        CropName = cropName;
        CropType = cropType;
    }

    public int CropId { get => _cropId; set => _cropId = value; }
    public string CropName { get => _cropName; set => _cropName = value; }
    public string CropType { get => _cropType; set => _cropType = value; }
}
