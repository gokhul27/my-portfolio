using Asp.Versioning;
using Portfolio.Application.Common.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Features.Experiences.Commands.CreateExperience;
using Portfolio.Application.Features.Experiences.Commands.DeleteExperience;
using Portfolio.Application.Features.Experiences.Commands.UpdateExperience;
using Portfolio.Application.Features.Experiences.Dtos;
using Portfolio.Application.Features.Experiences.Queries.GetExperiences;

namespace Portfolio.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/experiences")]
public class ExperiencesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyCollection<ExperienceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ExperienceDto>>> GetAll(CancellationToken cancellationToken)
    {
        var experiences = await sender.Send(new GetExperiencesQuery(), cancellationToken);
        return Ok(experiences);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<int>> Create(CreateExperienceCommand command, CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { version = "1.0" }, id);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateExperienceCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        await sender.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteExperienceCommand(id), cancellationToken);
        return NoContent();
    }
}
