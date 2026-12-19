using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features.Contact.Commands.SubmitContactMessage;

public class SubmitContactMessageCommandHandler(IApplicationDbContext context)
    : IRequestHandler<SubmitContactMessageCommand, int>
{
    public async Task<int> Handle(SubmitContactMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new ContactMessage
        {
            Name = request.Name,
            Email = request.Email,
            Subject = request.Subject,
            Message = request.Message,
        };

        context.ContactMessages.Add(message);
        await context.SaveChangesAsync(cancellationToken);

        return message.Id;
    }
}
