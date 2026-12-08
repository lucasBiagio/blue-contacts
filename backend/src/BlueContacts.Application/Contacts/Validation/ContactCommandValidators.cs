using BlueContacts.Application.Contacts.Commands;
using BlueContacts.Application.Contacts.Queries;
using FluentValidation;

namespace BlueContacts.Application.Contacts.Validation;

public sealed class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
{
    public CreateContactCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().Length(2, 100);
        RuleFor(command => command.Email).NotEmpty().MaximumLength(254).EmailAddress();
        RuleFor(command => command.Phone).NotEmpty().Must(ContactValidationRules.IsBrazilianPhone)
            .WithMessage("Phone must contain a Brazilian DDD and 10 or 11 digits.");
    }
}

public sealed class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().Length(2, 100);
        RuleFor(command => command.Email).NotEmpty().MaximumLength(254).EmailAddress();
        RuleFor(command => command.Phone).NotEmpty().Must(ContactValidationRules.IsBrazilianPhone)
            .WithMessage("Phone must contain a Brazilian DDD and 10 or 11 digits.");
    }
}

public sealed class SetFavoriteCommandValidator : AbstractValidator<SetFavoriteCommand>
{
}

public sealed class ContactListQueryValidator : AbstractValidator<ContactListQuery>
{
    private static readonly string[] SortFields = ["name", "email", "phone", "createdAt", "updatedAt"];

    public ContactListQueryValidator()
    {
        RuleFor(query => query.Search).MaximumLength(100);
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        RuleFor(query => query).Must(query => (long)(query.Page - 1) * query.PageSize <= int.MaxValue)
            .WithMessage("page and pageSize exceed the supported pagination range.");
        RuleFor(query => query.SortBy).Must(value => SortFields.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("sortBy must be one of: name, email, phone, createdAt, updatedAt.");
        RuleFor(query => query.SortDirection).Must(value => string.Equals(value, "asc", StringComparison.OrdinalIgnoreCase)
                                                        || string.Equals(value, "desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("sortDirection must be asc or desc.");
    }
}

internal static class ContactValidationRules
{
    internal static bool IsBrazilianPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return false;
        }

        var digits = 0;
        var first = '\0';
        var second = '\0';
        foreach (var character in phone)
        {
            if (char.IsDigit(character))
            {
                digits++;
                if (digits == 1)
                {
                    first = character;
                }
                else if (digits == 2)
                {
                    second = character;
                }
            }
            else if (character is not (' ' or '-' or '(' or ')'))
            {
                return false;
            }
        }

        return digits is 10 or 11 && first != '0' && second != '0';
    }
}
