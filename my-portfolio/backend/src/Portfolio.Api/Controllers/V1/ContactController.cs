using Asp.Versioning;
using Portfolio.Application.Common.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Features.Contact.Commands.SubmitContactMessage;
using Portfolio.Application.Features.Contact.Dtos;
using Portfolio.Application.Features.Contact.Queries.GetContactMessages;

namespace Portfolio.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contact")]
public class ContactController(ISender sender) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<int>> Submit(SubmitContactMessageCommand command, CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, id);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IReadOnlyCollection<ContactMessageDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ContactMessageDto>>> GetAll(CancellationToken cancellationToken)
    {
        var messages = await sender.Send(new GetContactMessagesQuery(), cancellationToken);
        return Ok(messages);
    }
}
