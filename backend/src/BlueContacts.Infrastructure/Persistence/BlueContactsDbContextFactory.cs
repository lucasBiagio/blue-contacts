using BlueContacts.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BlueContacts.Infrastructure.Persistence;

public sealed class BlueContactsDbContextFactory : IDesignTimeDbContextFactory<BlueContactsDbContext>
{
    public BlueContactsDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Postgres");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings__Postgres is required for EF Core design-time operations.");
        }

        var options = new DbContextOptionsBuilder<BlueContactsDbContext>().UseNpgsql(connectionString).Options;
        return new BlueContactsDbContext(options);
    }
}
