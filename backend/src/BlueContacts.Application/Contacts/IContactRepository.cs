using BlueContacts.Application.Contacts.Queries;
using BlueContacts.Domain.Contacts;

namespace BlueContacts.Application.Contacts;

public interface IContactRepository
{
    Task<ContactPage> GetPageAsync(Guid ownerId, ContactListQuery query, CancellationToken cancellationToken);

    Task<Contact?> GetByIdAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken);

    Task AddAsync(Contact contact, CancellationToken cancellationToken);

    Task UpdateAsync(Contact contact, CancellationToken cancellationToken);

    Task DeleteAsync(Contact contact, CancellationToken cancellationToken);
}
