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
