using Microsoft.AspNetCore.Identity;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Infrastructure.Identity;

public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{
    public async Task<IdentityValidationResult> ValidateCredentialsAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            return new IdentityValidationResult(false, null, []);
        }

        var roles = await userManager.GetRolesAsync(user);

        return new IdentityValidationResult(true, user.Id, [.. roles]);
    }
}
