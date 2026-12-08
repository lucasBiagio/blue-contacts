using BlueContacts.Application.Auth;
using BlueContacts.Application.Common;
using BlueContacts.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace BlueContacts.Infrastructure.Auth;

public sealed class IdentityAuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, IOptions<JwtOptions> jwtOptions) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterCommand command, CancellationToken cancellationToken)
    {
        JwtTokenService.ValidateConfiguration(jwtOptions.Value);
        var email = command.Email.Trim();
        var user = new ApplicationUser { Id = Guid.NewGuid(), Email = email, UserName = email, LockoutEnabled = true };
        var result = await userManager.CreateAsync(user, command.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(error => error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException("An account with this email already exists.");
            }

            if (result.Errors.All(IsExpectedValidationFailure))
            {
                throw new IdentityValidationException();
            }

            throw new OperationFailedException("Unable to register the account.");
        }

        return tokenService.Create(user);
    }

    private static bool IsExpectedValidationFailure(IdentityError error) => error.Code is
        "InvalidUserName" or
        "InvalidEmail" or
        "PasswordTooShort" or
        "PasswordRequiresNonAlphanumeric" or
        "PasswordRequiresDigit" or
        "PasswordRequiresLower" or
        "PasswordRequiresUpper" or
        "PasswordRequiresUniqueChars";

    public async Task<AuthResponse> LoginAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(command.Email.Trim());
        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            throw new InvalidCredentialsException();
        }

        if (!await userManager.CheckPasswordAsync(user, command.Password))
        {
            await userManager.AccessFailedAsync(user);
            throw new InvalidCredentialsException();
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return tokenService.Create(user);
    }

    public async Task<AuthUserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : new AuthUserDto(user.Id, user.Email ?? string.Empty);
    }
}
