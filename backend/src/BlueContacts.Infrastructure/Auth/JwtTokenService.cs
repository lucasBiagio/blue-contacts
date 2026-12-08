using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BlueContacts.Application.Auth;
using BlueContacts.Application.Common;
using BlueContacts.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BlueContacts.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SigningKey { get; init; } = string.Empty;
}

public interface ITokenService
{
    AuthResponse Create(ApplicationUser user);
}

public sealed class JwtTokenService(IOptions<JwtOptions> options, IClock clock) : ITokenService
{
    internal static void ValidateConfiguration(JwtOptions settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Issuer)
            || string.IsNullOrWhiteSpace(settings.Audience)
            || Encoding.UTF8.GetByteCount(settings.SigningKey) < 32)
        {
            throw new ServiceUnavailableException("JWT configuration is invalid.");
        }
    }

    public AuthResponse Create(ApplicationUser user)
    {
        var settings = options.Value;
        ValidateConfiguration(settings);

        var expiresAtUtc = clock.UtcNow.AddMinutes(60);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            [new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty)],
            notBefore: clock.UtcNow,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc, new AuthUserDto(user.Id, user.Email ?? string.Empty));
    }
}
