using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Features.Contact.Dtos;

namespace Portfolio.Application.Features.Contact.Queries.GetContactMessages;

public record GetContactMessagesQuery : IRequest<IReadOnlyCollection<ContactMessageDto>>;
