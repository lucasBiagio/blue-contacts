namespace BlueContacts.Application.Auth;

public sealed record RegisterCommand(string Email, string Password);

public sealed record LoginCommand(string Email, string Password);

public sealed record AuthUserDto(Guid Id, string Email);

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, AuthUserDto User);

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterCommand command, CancellationToken cancellationToken);

    Task<AuthResponse> LoginAsync(LoginCommand command, CancellationToken cancellationToken);

    Task<AuthUserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken);
}
