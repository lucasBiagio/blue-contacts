using BlueContacts.Application.Contacts.Queries;
using BlueContacts.Application.Contacts.Validation;

namespace BlueContacts.UnitTests.Application;

public sealed class ContactQueryValidatorTests
{
    [Theory]
    [InlineData(0, 10, "name", "asc")]
    [InlineData(1, 101, "name", "asc")]
    [InlineData(1, 10, "unknown", "asc")]
    [InlineData(1, 10, "name", "sideways")]
    public void InvalidListQueryFails(int page, int pageSize, string sortBy, string sortDirection)
    {
        var validator = new ContactListQueryValidator();

        var result = validator.Validate(new ContactListQuery(null, page, pageSize, sortBy, sortDirection));

        Assert.False(result.IsValid);
    }
}
