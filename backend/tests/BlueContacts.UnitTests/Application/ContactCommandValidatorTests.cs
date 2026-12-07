using BlueContacts.Application.Contacts.Commands;
using BlueContacts.Application.Contacts.Validation;

namespace BlueContacts.UnitTests.Application;

public sealed class ContactCommandValidatorTests
{
    private readonly CreateContactCommandValidator _validator = new();

    [Fact]
    public void ValidCreateCommandPasses()
    {
        var result = _validator.Validate(new CreateContactCommand("Ana Silva", "ana@example.com", "(19) 99999-9999"));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("A", "ana@example.com", "19999999999")]
    [InlineData("Ana", "invalid", "19999999999")]
    [InlineData("Ana", "ana@example.com", "199999999")]
    public void InvalidCreateCommandFails(string name, string email, string phone)
    {
        var result = _validator.Validate(new CreateContactCommand(name, email, phone));

        Assert.False(result.IsValid);
    }
}
