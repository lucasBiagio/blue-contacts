using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

namespace BlueContacts.IntegrationTests;

public sealed class SecurityAndIsolationIntegrationTests : IClassFixture<TestApiFactory>
{
    private const string Issuer = "bluecontacts-integration";
    private const string Audience = "bluecontacts-integration-client";
    private const string SigningKey = "integration-test-signing-key-with-at-least-32-bytes";
    private readonly TestApiFactory _factory;

    public SecurityAndIsolationIntegrationTests(TestApiFactory factory) => _factory = factory;

    [Fact]
    public async Task ContactOwnershipFiltersListsAndLeavesOtherOwnersContactUnchangedAfterDeniedMutations()
    {
        using var owner = _factory.CreateClient();
        using var outsider = _factory.CreateClient();
        await AuthorizeAsync(owner, $"owner-{Guid.NewGuid():N}@example.test");
        await AuthorizeAsync(outsider, $"outsider-{Guid.NewGuid():N}@example.test");

        var created = await owner.PostAsJsonAsync("/api/contacts", Contact("Owner Contact", "owner.contact@example.test"));
        var contact = await ReadJsonAsync(created);
        var contactId = contact.GetProperty("id").GetGuid();

        var foreignList = await outsider.GetFromJsonAsync<JsonElement>("/api/contacts?search=Owner&page=1&pageSize=10&sortBy=name&sortDirection=asc");
        var foreignGet = await outsider.GetAsync($"/api/contacts/{contactId}");
        var foreignUpdate = await outsider.PutAsJsonAsync($"/api/contacts/{contactId}", Contact("Changed", "changed@example.test"));
        var foreignFavorite = await outsider.PatchAsJsonAsync($"/api/contacts/{contactId}/favorite", new { isFavorite = true });
        var foreignDelete = await outsider.DeleteAsync($"/api/contacts/{contactId}");
        var ownerAfterDeniedAttempts = await owner.GetFromJsonAsync<JsonElement>($"/api/contacts/{contactId}");

        Assert.Equal(0, foreignList.GetProperty("totalCount").GetInt32());
        Assert.Empty(foreignList.GetProperty("items").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, foreignGet.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignFavorite.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal("Owner Contact", ownerAfterDeniedAttempts.GetProperty("name").GetString());
        Assert.Equal("owner.contact@example.test", ownerAfterDeniedAttempts.GetProperty("email").GetString());
        Assert.False(ownerAfterDeniedAttempts.GetProperty("isFavorite").GetBoolean());
    }

    [Fact]
    public async Task ContactUpdateConflictAndDatabaseUniqueConstraintAreEnforcedPerOwner()
    {
        using var client = _factory.CreateClient();
        var userId = await AuthorizeAsync(client, $"unique-{Guid.NewGuid():N}@example.test");
        var first = await client.PostAsJsonAsync("/api/contacts", Contact("First Contact", "first@example.test"));
        var second = await client.PostAsJsonAsync("/api/contacts", Contact("Second Contact", "second@example.test"));
        var secondBody = await ReadJsonAsync(second);
        var secondId = secondBody.GetProperty("id").GetGuid();

        var updateConflict = await client.PutAsJsonAsync($"/api/contacts/{secondId}", Contact("Second Contact", "FIRST@example.test"));

        await using var connection = new NpgsqlConnection(_factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            "INSERT INTO contacts (id, owner_id, name, email, normalized_email, phone, is_favorite, created_at_utc, updated_at_utc) VALUES (@id, @ownerId, @name, @email, @normalizedEmail, @phone, false, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);",
            connection);
        command.Parameters.AddWithValue("id", Guid.NewGuid());
        command.Parameters.AddWithValue("ownerId", userId);
        command.Parameters.AddWithValue("name", "Direct duplicate");
        command.Parameters.AddWithValue("email", "first@example.test");
        command.Parameters.AddWithValue("normalizedEmail", "FIRST@EXAMPLE.TEST");
        command.Parameters.AddWithValue("phone", "19999999999");
        var databaseConflict = await Assert.ThrowsAsync<PostgresException>(async () => await command.ExecuteNonQueryAsync());
        var secondAfterConflict = await client.GetFromJsonAsync<JsonElement>($"/api/contacts/{secondId}");

        Assert.Equal(HttpStatusCode.Conflict, updateConflict.StatusCode);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, databaseConflict.SqlState);
        Assert.Equal("ux_contacts_owner_normalized_email", databaseConflict.ConstraintName);
        Assert.Equal("second@example.test", secondAfterConflict.GetProperty("email").GetString());
    }

    [Fact]
    public async Task JwtRejectsMalformedExpiredAndWronglySignedTokens()
    {
        using var client = _factory.CreateClient();
        var expired = CreateToken(DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1), SigningKey);
        var wrongSignature = CreateToken(DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddHours(1), "different-test-signing-key-with-at-least-32-bytes");

        var malformed = await GetContactsWithTokenAsync(client, "not-a-jwt");
        var expiredResponse = await GetContactsWithTokenAsync(client, expired);
        var wrongSignatureResponse = await GetContactsWithTokenAsync(client, wrongSignature);

        Assert.Equal(HttpStatusCode.Unauthorized, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, expiredResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongSignatureResponse.StatusCode);
    }

    [Fact]
    public async Task TrimmedBoundaryValuesAreAcceptedAndPersistedNormalized()
    {
        using var client = _factory.CreateClient();
        await AuthorizeAsync(client, $"trim-{Guid.NewGuid():N}@example.test");
        var name = $"  {new string('N', 100)}  ";
        var email = $"  trim@example.test  ";

        var response = await client.PostAsJsonAsync("/api/contacts", new { name, email, phone = "(19) 99999-9999" });
        var body = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(new string('N', 100), body.GetProperty("name").GetString());
        Assert.Equal("trim@example.test", body.GetProperty("email").GetString());
        Assert.Equal("19999999999", body.GetProperty("phone").GetString());
    }

    private static object Contact(string name, string email) => new { name, email, phone = "(19) 99999-9999" };

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>())!;
    }

    private static async Task<Guid> AuthorizeAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password = "Password123" });
        var body = await ReadJsonAsync(response);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return body.GetProperty("user").GetProperty("id").GetGuid();
    }

    private static async Task<HttpResponseMessage> GetContactsWithTokenAsync(HttpClient client, string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/contacts");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await client.SendAsync(request);
    }

    private static string CreateToken(DateTime notBeforeUtc, DateTime expiresAtUtc, string signingKey)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var token = new JwtSecurityToken(
            Issuer,
            Audience,
            [new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString())],
            notBefore: notBeforeUtc,
            expires: expiresAtUtc,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
