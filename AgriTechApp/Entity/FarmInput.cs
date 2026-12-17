namespace AgriTechApp.Entity;

public class FarmInput
{
    private int _inputId;
    private string _inputName = string.Empty;
    private string _inputType = string.Empty;
    private bool _isRestricted;

    public FarmInput() { }
    public FarmInput(int inputId, string inputName, string inputType, bool isRestricted)
    {
        InputId = inputId;
        InputName = inputName;
        InputType = inputType;
        IsRestricted = isRestricted;
    }

    public int InputId { get => _inputId; set => _inputId = value; }
    public string InputName { get => _inputName; set => _inputName = value; }
    public string InputType { get => _inputType; set => _inputType = value; }
    public bool IsRestricted { get => _isRestricted; set => _isRestricted = value; }
}
