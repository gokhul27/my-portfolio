using Mapster;
using Portfolio.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Features.Contact.Dtos;

namespace Portfolio.Application.Features.Contact.Queries.GetContactMessages;

public class GetContactMessagesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetContactMessagesQuery, IReadOnlyCollection<ContactMessageDto>>
{
    public async Task<IReadOnlyCollection<ContactMessageDto>> Handle(GetContactMessagesQuery request, CancellationToken cancellationToken)
    {
        var messages = await context.ContactMessages
            .OrderByDescending(message => message.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return messages.Adapt<List<ContactMessageDto>>();
    }
}
