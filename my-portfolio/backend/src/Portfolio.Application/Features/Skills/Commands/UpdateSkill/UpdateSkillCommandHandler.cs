using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;

namespace Portfolio.Application.Features.Skills.Commands.UpdateSkill;

public class UpdateSkillCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateSkillCommand>
{
    public async Task<Unit> Handle(UpdateSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = await context.Skills.FindAsync([request.Id], cancellationToken);

        if (skill is null)
        {
            throw new NotFoundException(nameof(Skill), request.Id);
        }

        skill.Name = request.Name;
        skill.Category = request.Category;
        skill.ProficiencyLevel = request.ProficiencyLevel;
        skill.IconUrl = request.IconUrl;
        skill.DisplayOrder = request.DisplayOrder;
        skill.UpdatedAtUtc = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
