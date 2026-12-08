using BlueContacts.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;
using Testcontainers.PostgreSql;

namespace BlueContacts.IntegrationTests;

public sealed class TestApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("bluecontacts_tests")
        .WithUsername("bluecontacts")
        .WithPassword("bluecontacts")
        .Build();

    public string ConnectionString => _database.GetConnectionString();
    public string SigningKey { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    public async Task InitializeAsync()
    {
        await _database.StartAsync();
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BlueContactsDbContext>();
        await context.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _database.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Postgres", _database.GetConnectionString());
        builder.UseSetting("Jwt:Issuer", "bluecontacts-integration");
        builder.UseSetting("Jwt:Audience", "bluecontacts-integration-client");
        builder.UseSetting("Jwt:SigningKey", SigningKey);
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Postgres"] = _database.GetConnectionString(),
            ["Jwt:Issuer"] = "bluecontacts-integration",
            ["Jwt:Audience"] = "bluecontacts-integration-client",
            ["Jwt:SigningKey"] = SigningKey
        }));
    }
}
