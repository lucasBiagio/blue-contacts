using BlueContacts.Application.Auth;
using BlueContacts.Application.Common;
using BlueContacts.Application.Contacts;
using BlueContacts.Application.Contacts.Queries;
using BlueContacts.Domain.Contacts;

namespace BlueContacts.Infrastructure.Services;

public sealed class UnavailableAuthService : IAuthService
{
    public Task<AuthResponse> RegisterAsync(RegisterCommand command, CancellationToken cancellationToken) => throw Unavailable();
    public Task<AuthResponse> LoginAsync(LoginCommand command, CancellationToken cancellationToken) => throw Unavailable();
    public Task<AuthUserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken) => throw Unavailable();
    private static ServiceUnavailableException Unavailable() => new("Database configuration is unavailable.");
}

public sealed class UnavailableContactRepository : IContactRepository
{
    public Task AddAsync(Contact contact, CancellationToken cancellationToken) => throw Unavailable();
    public Task DeleteAsync(Contact contact, CancellationToken cancellationToken) => throw Unavailable();
    public Task<Contact?> GetByIdAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken) => throw Unavailable();
    public Task<ContactPage> GetPageAsync(Guid ownerId, ContactListQuery query, CancellationToken cancellationToken) => throw Unavailable();
    public Task UpdateAsync(Contact contact, CancellationToken cancellationToken) => throw Unavailable();
    private static ServiceUnavailableException Unavailable() => new("Database configuration is unavailable.");
}
