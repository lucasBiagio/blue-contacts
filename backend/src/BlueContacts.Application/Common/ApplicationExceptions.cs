namespace BlueContacts.Application.Common;

public abstract class ApplicationException(string message) : Exception(message);

public sealed class ConflictException(string message) : ApplicationException(message);

public sealed class NotFoundException(string message) : ApplicationException(message);

public sealed class InvalidCredentialsException() : ApplicationException("Invalid email or password.");

public sealed class ServiceUnavailableException(string message) : ApplicationException(message);

public sealed class OperationFailedException(string message) : ApplicationException(message);

public sealed class IdentityValidationException() : ApplicationException("Registration validation failed.");

public interface IClock
{
    DateTime UtcNow { get; }
}
