using Asp.Versioning;
using Portfolio.Application.Common.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Features.Skills.Commands.CreateSkill;
using Portfolio.Application.Features.Skills.Commands.DeleteSkill;
using Portfolio.Application.Features.Skills.Commands.UpdateSkill;
using Portfolio.Application.Features.Skills.Dtos;
using Portfolio.Application.Features.Skills.Queries.GetSkills;

namespace Portfolio.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/skills")]
public class SkillsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyCollection<SkillDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<SkillDto>>> GetAll(CancellationToken cancellationToken)
    {
        var skills = await sender.Send(new GetSkillsQuery(), cancellationToken);
        return Ok(skills);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<int>> Create(CreateSkillCommand command, CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { version = "1.0" }, id);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateSkillCommand command, CancellationToken cancellationToken)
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
        await sender.Send(new DeleteSkillCommand(id), cancellationToken);
        return NoContent();
    }
}
