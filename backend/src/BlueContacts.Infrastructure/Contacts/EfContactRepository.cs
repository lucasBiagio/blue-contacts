using BlueContacts.Application.Contacts;
using BlueContacts.Application.Contacts.Queries;
using BlueContacts.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlueContacts.Infrastructure.Contacts;

public sealed class EfContactRepository(BlueContactsDbContext dbContext) : IContactRepository
{
    public async Task<ContactPage> GetPageAsync(Guid ownerId, ContactListQuery query, CancellationToken cancellationToken)
    {
        var contacts = dbContext.Contacts.AsNoTracking().Where(contact => contact.OwnerId == ownerId);
        if (query.FavoritesOnly == true)
        {
            contacts = contacts.Where(contact => contact.IsFavorite);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            var normalizedSearch = search.ToUpperInvariant();
            var phoneSearch = new string(search.Where(char.IsDigit).ToArray());
            var likePattern = $"%{EscapeLikePattern(search)}%";
            contacts = contacts.Where(contact =>
                EF.Functions.ILike(contact.Name, likePattern, "\\") ||
                EF.Functions.ILike(contact.Email, likePattern, "\\") ||
                (phoneSearch.Length > 0 && contact.Phone.Contains(phoneSearch)));
        }

        contacts = ApplyOrdering(contacts, query);
        var totalCount = await contacts.CountAsync(cancellationToken);
        var offset = checked((int)((long)(query.Page - 1) * query.PageSize));
        var items = await contacts.Skip(offset).Take(query.PageSize).ToListAsync(cancellationToken);
        return new ContactPage(items, totalCount);
    }

    public Task<BlueContacts.Domain.Contacts.Contact?> GetByIdAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken) =>
        dbContext.Contacts.SingleOrDefaultAsync(contact => contact.Id == contactId && contact.OwnerId == ownerId, cancellationToken);

    public async Task AddAsync(BlueContacts.Domain.Contacts.Contact contact, CancellationToken cancellationToken)
    {
        dbContext.Contacts.Add(contact);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(BlueContacts.Domain.Contacts.Contact contact, CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync(BlueContacts.Domain.Contacts.Contact contact, CancellationToken cancellationToken)
    {
        dbContext.Contacts.Remove(contact);
        await SaveChangesAsync(cancellationToken);
    }

    private async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            throw PersistenceExceptionMapper.Map(exception);
        }
    }

    private static string EscapeLikePattern(string value) => value
        .Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("%", "\\%", StringComparison.Ordinal)
        .Replace("_", "\\_", StringComparison.Ordinal);

    private static IQueryable<BlueContacts.Domain.Contacts.Contact> ApplyOrdering(
        IQueryable<BlueContacts.Domain.Contacts.Contact> contacts,
        ContactListQuery query)
    {
        var descending = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        return query.SortBy.ToLowerInvariant() switch
        {
            "email" => descending ? contacts.OrderByDescending(contact => contact.Email).ThenByDescending(contact => contact.Id) : contacts.OrderBy(contact => contact.Email).ThenBy(contact => contact.Id),
            "phone" => descending ? contacts.OrderByDescending(contact => contact.Phone).ThenByDescending(contact => contact.Id) : contacts.OrderBy(contact => contact.Phone).ThenBy(contact => contact.Id),
            "createdat" => descending ? contacts.OrderByDescending(contact => contact.CreatedAtUtc).ThenByDescending(contact => contact.Id) : contacts.OrderBy(contact => contact.CreatedAtUtc).ThenBy(contact => contact.Id),
            "updatedat" => descending ? contacts.OrderByDescending(contact => contact.UpdatedAtUtc).ThenByDescending(contact => contact.Id) : contacts.OrderBy(contact => contact.UpdatedAtUtc).ThenBy(contact => contact.Id),
            _ => descending ? contacts.OrderByDescending(contact => contact.Name).ThenByDescending(contact => contact.Id) : contacts.OrderBy(contact => contact.Name).ThenBy(contact => contact.Id)
        };
    }
}
