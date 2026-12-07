namespace BlueContacts.Application.Contacts.Commands;

public sealed record CreateContactCommand(string Name, string Email, string Phone);

public sealed record UpdateContactCommand(string Name, string Email, string Phone);

public sealed record SetFavoriteCommand(bool IsFavorite);
