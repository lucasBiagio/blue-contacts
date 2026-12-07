using BlueContacts.Application.Contacts;
using BlueContacts.Application.Contacts.Commands;
using BlueContacts.Application.Contacts.Queries;
using BlueContacts.Application.Common;
using BlueContacts.Domain.Contacts;
using FluentValidation;
using NSubstitute;

namespace BlueContacts.UnitTests.Application;

public sealed class ContactServiceTests
{
    private static readonly Guid OwnerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly IValidator<CreateContactCommand> _createValidator = Substitute.For<IValidator<CreateContactCommand>>();
    private readonly IValidator<UpdateContactCommand> _updateValidator = Substitute.For<IValidator<UpdateContactCommand>>();
    private readonly IValidator<SetFavoriteCommand> _favoriteValidator = Substitute.For<IValidator<SetFavoriteCommand>>();
    private readonly IValidator<ContactListQuery> _listValidator = Substitute.For<IValidator<ContactListQuery>>();

    [Fact]
    public async Task GetByIdDoesNotReturnAnotherOwnersContact()
    {
        var service = CreateService();
        _repository.GetByIdAsync(OwnerId, Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Contact?)null);

        var result = await service.GetByIdAsync(OwnerId, Guid.NewGuid(), CancellationToken.None);

        Assert.Null(result);
        await _repository.Received(1).GetByIdAsync(OwnerId, Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    private ContactService CreateService() => new(
        _repository,
        _clock,
        _createValidator,
        _updateValidator,
        _favoriteValidator,
        _listValidator);
}
