namespace Portfolio.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<IdentityValidationResult> ValidateCredentialsAsync(string email, string password);
}

public record IdentityValidationResult(bool Succeeded, string? UserId, IReadOnlyCollection<string> Roles);
