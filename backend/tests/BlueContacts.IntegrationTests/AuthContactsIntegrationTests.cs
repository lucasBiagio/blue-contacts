using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace BlueContacts.IntegrationTests;

public sealed class AuthContactsIntegrationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public AuthContactsIntegrationTests(TestApiFactory factory) => _factory = factory;

    [Fact]
    public async Task RegisterLoginAndUnauthorizedContactsFollowTheContract()
    {
        using var client = _factory.CreateClient();
        var email = $"user-{Guid.NewGuid():N}@example.test";

        var register = await client.PostAsJsonAsync("/api/auth/register", new { email, password = "Password123" });
        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Password123" });
        var invalidLogin = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "wrong" });
        var invalidRegister = await client.PostAsJsonAsync("/api/auth/register", new { email = "not-an-email", password = "short" });
        var contacts = await client.GetAsync("/api/contacts");

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, invalidLogin.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidRegister.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, contacts.StatusCode);
    }

    [Fact]
    public async Task ContactsAreOwnerScopedAndEnforcePerOwnerNormalizedEmailUniqueness()
    {
        using var userOne = _factory.CreateClient();
        using var userTwo = _factory.CreateClient();
        await AuthorizeAsync(userOne, $"owner-one-{Guid.NewGuid():N}@example.test");
        await AuthorizeAsync(userTwo, $"owner-two-{Guid.NewGuid():N}@example.test");
        var payload = new { name = "Ana Silva", email = "ana@example.test", phone = "(19) 99999-9999" };

        var created = await userOne.PostAsJsonAsync("/api/contacts", payload);
        var createdJson = await created.Content.ReadFromJsonAsync<JsonElement>();
        var contactId = createdJson.GetProperty("id").GetGuid();
        var duplicate = await userOne.PostAsJsonAsync("/api/contacts", new { name = "Another", email = "ANA@example.test", phone = "11999999999" });
        var allowedForOtherOwner = await userTwo.PostAsJsonAsync("/api/contacts", payload);
        var crossOwnerRead = await userTwo.GetAsync($"/api/contacts/{contactId}");
        var favorite = await userOne.PatchAsJsonAsync($"/api/contacts/{contactId}/favorite", new { isFavorite = true });
        var list = await userOne.GetAsync("/api/contacts?search=Ana&page=1&pageSize=10&sortBy=name&sortDirection=asc&favoritesOnly=true");
        var deleted = await userOne.DeleteAsync($"/api/contacts/{contactId}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, allowedForOtherOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossOwnerRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, favorite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    private static async Task AuthorizeAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password = "Password123" });
        response.EnsureSuccessStatusCode();
        var document = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", document.GetProperty("accessToken").GetString());
    }
}
