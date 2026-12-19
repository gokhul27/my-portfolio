using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Exceptions;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Features.Auth.Dtos;

namespace Portfolio.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(IIdentityService identityService, IJwtTokenGenerator jwtTokenGenerator)
    : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private const int TokenLifetimeMinutes = 60;

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await identityService.ValidateCredentialsAsync(request.Email, request.Password);

        if (!result.Succeeded || result.UserId is null)
        {
            throw new AuthenticationException("Invalid email or password.");
        }

        var accessToken = jwtTokenGenerator.GenerateToken(result.UserId, request.Email, result.Roles);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(TokenLifetimeMinutes),
            Email = request.Email,
        };
    }
}
