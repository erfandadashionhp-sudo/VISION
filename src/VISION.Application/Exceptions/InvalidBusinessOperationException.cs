namespace VISION.Application.Exceptions;

public sealed class InvalidBusinessOperationException : Exception
{
    public InvalidBusinessOperationException(string message)
        : base(message)
    {
    }
}
