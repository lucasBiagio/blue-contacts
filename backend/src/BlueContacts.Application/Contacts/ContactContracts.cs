using BlueContacts.Domain.Contacts;

namespace BlueContacts.Application.Contacts;

public sealed record ContactDto(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    bool IsFavorite,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record ContactPage(IReadOnlyList<Contact> Items, int TotalCount);

public static class ContactMapping
{
    public static ContactDto ToDto(this Contact contact) => new(
        contact.Id,
        contact.Name,
        contact.Email,
        contact.Phone,
        contact.IsFavorite,
        contact.CreatedAtUtc,
        contact.UpdatedAtUtc);
}
