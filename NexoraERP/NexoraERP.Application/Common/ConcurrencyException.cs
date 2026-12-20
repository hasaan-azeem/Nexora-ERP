
namespace NexoraERP.Application.Common;

public class ConcurrencyException : Exception
{
    public ConcurrencyException(
        string message,
        Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
