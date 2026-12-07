using BlueContacts.Domain.Contacts;

namespace BlueContacts.UnitTests.Domain;

public sealed class ContactTests
{
    private static readonly Guid OwnerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly DateTime CreatedAtUtc = new(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void CreateWithValidValuesNormalizesAndSetsDefaults()
    {
        var contact = Contact.Create(
            OwnerId,
            "  Ana Silva  ",
            "  Ana.Silva@Example.COM ",
            "(19) 99999-9999",
            CreatedAtUtc);

        Assert.Equal(OwnerId, contact.OwnerId);
        Assert.Equal("Ana Silva", contact.Name);
        Assert.Equal("Ana.Silva@Example.COM", contact.Email);
        Assert.Equal("ANA.SILVA@EXAMPLE.COM", contact.NormalizedEmail);
        Assert.Equal("19999999999", contact.Phone);
        Assert.False(contact.IsFavorite);
        Assert.Equal(CreatedAtUtc, contact.CreatedAtUtc);
        Assert.Equal(CreatedAtUtc, contact.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public void CreateWithInvalidNameThrowsDomainValidationException(string name)
    {
        var exception = Assert.Throws<DomainValidationException>(() => Contact.Create(
            OwnerId,
            name,
            "ana@example.com",
            "19999999999",
            CreatedAtUtc));

        Assert.Equal("name", exception.Field);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("ana@")]
    [InlineData("ana example.com")]
    public void CreateWithInvalidEmailThrowsDomainValidationException(string email)
    {
        var exception = Assert.Throws<DomainValidationException>(() => Contact.Create(
            OwnerId,
            "Ana Silva",
            email,
            "19999999999",
            CreatedAtUtc));

        Assert.Equal("email", exception.Field);
    }

    [Theory]
    [InlineData("199999999")]
    [InlineData("199999999999")]
    [InlineData("19A99999999")]
    [InlineData("0099999999")]
    public void CreateWithInvalidPhoneThrowsDomainValidationException(string phone)
    {
        var exception = Assert.Throws<DomainValidationException>(() => Contact.Create(
            OwnerId,
            "Ana Silva",
            "ana@example.com",
            phone,
            CreatedAtUtc));

        Assert.Equal("phone", exception.Field);
    }

    [Fact]
    public void UpdatePreservesIdentityOwnerFavoriteAndCreatedAt()
    {
        var contact = Contact.Create(OwnerId, "Ana Silva", "ana@example.com", "19999999999", CreatedAtUtc);
        var updatedAtUtc = CreatedAtUtc.AddMinutes(5);
        contact.SetFavorite(true, CreatedAtUtc.AddMinutes(1));

        contact.Update("Bia Souza", "bia@example.com", "(11) 98888-7777", updatedAtUtc);

        Assert.Equal(OwnerId, contact.OwnerId);
        Assert.Equal("Bia Souza", contact.Name);
        Assert.Equal("BIA@EXAMPLE.COM", contact.NormalizedEmail);
        Assert.Equal("11988887777", contact.Phone);
        Assert.True(contact.IsFavorite);
        Assert.Equal(CreatedAtUtc, contact.CreatedAtUtc);
        Assert.Equal(updatedAtUtc, contact.UpdatedAtUtc);
    }

    [Fact]
    public void SetFavoriteIsIdempotentAndOnlyAdvancesTimestampWhenStateChanges()
    {
        var contact = Contact.Create(OwnerId, "Ana Silva", "ana@example.com", "19999999999", CreatedAtUtc);
        var changedAtUtc = CreatedAtUtc.AddMinutes(2);

        contact.SetFavorite(false, changedAtUtc);
        Assert.Equal(CreatedAtUtc, contact.UpdatedAtUtc);

        contact.SetFavorite(true, changedAtUtc);
        Assert.True(contact.IsFavorite);
        Assert.Equal(changedAtUtc, contact.UpdatedAtUtc);
    }
}
