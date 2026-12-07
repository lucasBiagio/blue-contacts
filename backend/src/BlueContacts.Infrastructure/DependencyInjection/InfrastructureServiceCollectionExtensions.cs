using System.Security.Cryptography;
using System.Text;
using BlueContacts.Application.Auth;
using BlueContacts.Application.Common;
using BlueContacts.Application.Contacts;
using BlueContacts.Infrastructure.Auth;
using BlueContacts.Infrastructure.Contacts;
using BlueContacts.Infrastructure.Health;
using BlueContacts.Infrastructure.Identity;
using BlueContacts.Infrastructure.Persistence;
using BlueContacts.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;

namespace BlueContacts.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres");
        var configuredJwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IClock, SystemClock>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => ConfigureJwt(options, configuredJwt));
        services.AddAuthorization();

        var healthChecks = services.AddHealthChecks();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            healthChecks.AddCheck("postgres", () => HealthCheckResult.Unhealthy("ConnectionStrings:Postgres is not configured."), tags: ["ready"]);
            services.AddScoped<IAuthService, UnavailableAuthService>();
            services.AddScoped<IContactRepository, UnavailableContactRepository>();
            return services;
        }

        services.AddDbContext<BlueContactsDbContext>(options => options.UseNpgsql(connectionString));
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<BlueContactsDbContext>();
        services.AddScoped<IContactRepository, EfContactRepository>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, IdentityAuthService>();
        healthChecks.AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"]);

        return services;
    }

    private static void ConfigureJwt(JwtBearerOptions options, JwtOptions settings)
    {
        var isValid = !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience)
            && Encoding.UTF8.GetByteCount(settings.SigningKey) >= 32;
        var key = isValid ? Encoding.UTF8.GetBytes(settings.SigningKey) : RandomNumberGenerator.GetBytes(32);
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = isValid ? settings.Issuer : "unconfigured",
            ValidateAudience = true,
            ValidAudience = isValid ? settings.Audience : "unconfigured",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = "sub"
        };
    }
}
