namespace VISION.Application.Exceptions;

public sealed class InvalidReferenceException : Exception
{
    public InvalidReferenceException(string message)
        : base(message)
    {
    }
}
