using BlueContacts.Application.Common;
using BlueContacts.Application.Contacts.Commands;
using BlueContacts.Application.Contacts.Queries;
using BlueContacts.Domain.Contacts;
using FluentValidation;

namespace BlueContacts.Application.Contacts;

public sealed class ContactService(
    IContactRepository repository,
    IClock clock,
    IValidator<CreateContactCommand> createValidator,
    IValidator<UpdateContactCommand> updateValidator,
    IValidator<SetFavoriteCommand> favoriteValidator,
    IValidator<ContactListQuery> listValidator) : IContactService
{
    public async Task<ContactDto> CreateAsync(Guid ownerId, CreateContactCommand command, CancellationToken cancellationToken)
    {
        command = Normalize(command);
        await createValidator.ValidateAndThrowAsync(command, cancellationToken);
        var contact = Contact.Create(ownerId, command.Name, command.Email, command.Phone, clock.UtcNow);
        await repository.AddAsync(contact, cancellationToken);
        return contact.ToDto();
    }

    public async Task<PagedResult<ContactDto>> GetPageAsync(Guid ownerId, ContactListQuery query, CancellationToken cancellationToken)
    {
        await listValidator.ValidateAndThrowAsync(query, cancellationToken);
        var page = await repository.GetPageAsync(ownerId, query, cancellationToken);
        var totalPages = page.TotalCount == 0 ? 0 : (int)Math.Ceiling(page.TotalCount / (double)query.PageSize);
        return new PagedResult<ContactDto>(page.Items.Select(ContactMapping.ToDto).ToArray(), query.Page, query.PageSize, page.TotalCount, totalPages);
    }

    public async Task<ContactDto?> GetByIdAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken)
    {
        var contact = await repository.GetByIdAsync(ownerId, contactId, cancellationToken);
        return contact?.ToDto();
    }

    public async Task<ContactDto?> UpdateAsync(Guid ownerId, Guid contactId, UpdateContactCommand command, CancellationToken cancellationToken)
    {
        command = Normalize(command);
        await updateValidator.ValidateAndThrowAsync(command, cancellationToken);
        var contact = await repository.GetByIdAsync(ownerId, contactId, cancellationToken);
        if (contact is null)
        {
            return null;
        }

        contact.Update(command.Name, command.Email, command.Phone, clock.UtcNow);
        await repository.UpdateAsync(contact, cancellationToken);
        return contact.ToDto();
    }

    public async Task<ContactDto?> SetFavoriteAsync(Guid ownerId, Guid contactId, SetFavoriteCommand command, CancellationToken cancellationToken)
    {
        await favoriteValidator.ValidateAndThrowAsync(command, cancellationToken);
        var contact = await repository.GetByIdAsync(ownerId, contactId, cancellationToken);
        if (contact is null)
        {
            return null;
        }

        contact.SetFavorite(command.IsFavorite, clock.UtcNow);
        await repository.UpdateAsync(contact, cancellationToken);
        return contact.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid ownerId, Guid contactId, CancellationToken cancellationToken)
    {
        var contact = await repository.GetByIdAsync(ownerId, contactId, cancellationToken);
        if (contact is null)
        {
            return false;
        }

        await repository.DeleteAsync(contact, cancellationToken);
        return true;
    }

    private static CreateContactCommand Normalize(CreateContactCommand command) => new(
        command.Name?.Trim() ?? string.Empty,
        command.Email?.Trim() ?? string.Empty,
        command.Phone?.Trim() ?? string.Empty);

    private static UpdateContactCommand Normalize(UpdateContactCommand command) => new(
        command.Name?.Trim() ?? string.Empty,
        command.Email?.Trim() ?? string.Empty,
        command.Phone?.Trim() ?? string.Empty);
}
