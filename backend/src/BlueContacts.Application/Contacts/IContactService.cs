using BlueContacts.Application.Contacts.Commands;
using BlueContacts.Application.Contacts.Queries;

namespace BlueContacts.Application.Contacts;

public interface IContactService
{
    Task<ContactDto> CreateAsync(Guid ownerId, CreateContactCommand command, CancellationToken cancellationToken);

    Task<PagedResult<ContactDto>> GetPageAsync(Guid ownerId, ContactListQuery query, CancellationToken cancellationToken);

    Task<ContactDto?> GetByIdAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken);

    Task<ContactDto?> UpdateAsync(Guid ownerId, Guid contactId, UpdateContactCommand command, CancellationToken cancellationToken);

    Task<ContactDto?> SetFavoriteAsync(Guid ownerId, Guid contactId, SetFavoriteCommand command, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken);
}
