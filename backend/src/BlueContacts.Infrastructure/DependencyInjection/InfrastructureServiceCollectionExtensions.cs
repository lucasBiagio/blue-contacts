using BlueContacts.Infrastructure.Health;
using BlueContacts.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BlueContacts.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres");
        var healthChecks = services.AddHealthChecks();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            healthChecks.AddCheck(
                "postgres",
                () => HealthCheckResult.Unhealthy("ConnectionStrings:Postgres is not configured."),
                tags: ["ready"]);

            return services;
        }

        services.AddDbContext<BlueContactsDbContext>(options => options.UseNpgsql(connectionString));
        healthChecks.AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"]);

        return services;
    }
}
