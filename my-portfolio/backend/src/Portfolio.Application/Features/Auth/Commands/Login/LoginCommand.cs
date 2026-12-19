using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Features.Auth.Dtos;

namespace Portfolio.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponseDto>;
