namespace BlueContacts.Application.Contacts.Queries;

public sealed record ContactListQuery(
    string? Search,
    int Page = 1,
    int PageSize = 10,
    string SortBy = "name",
    string SortDirection = "asc",
    bool? FavoritesOnly = null);
