namespace AgriTechApp.Exception;

public class AgriTechException : System.Exception
{
    public AgriTechException(string message) : base(message) { }
    public AgriTechException(string message, System.Exception innerException) : base(message, innerException) { }
}

public sealed class BusinessRuleException : AgriTechException
{
    public BusinessRuleException(string message) : base(message) { }
}

public sealed class RecordNotFoundException : AgriTechException
{
    public RecordNotFoundException(string message) : base(message) { }
}

public sealed class InputValidationException : AgriTechException
{
    public InputValidationException(string message) : base(message) { }
}

public sealed class CropCycleOverlapException : AgriTechException
{
    public CropCycleOverlapException(string message) : base(message) { }
}

public sealed class RestrictedInputException : AgriTechException
{
    public RestrictedInputException(string message) : base(message) { }
}

public sealed class ProduceExceedsHarvestException : AgriTechException
{
    public ProduceExceedsHarvestException(string message) : base(message) { }
}

public sealed class SaleBelowReservePriceException : AgriTechException
{
    public SaleBelowReservePriceException(string message) : base(message) { }
}

public sealed class InsufficientProduceException : AgriTechException
{
    public InsufficientProduceException(string message) : base(message) { }
}
