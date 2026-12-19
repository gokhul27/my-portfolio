using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Contact.Commands.SubmitContactMessage;

public record SubmitContactMessageCommand(
    string Name,
    string Email,
    string Subject,
    string Message) : IRequest<int>;
