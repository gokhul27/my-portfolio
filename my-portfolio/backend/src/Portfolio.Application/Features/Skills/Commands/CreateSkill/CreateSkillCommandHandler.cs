using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features.Skills.Commands.CreateSkill;

public class CreateSkillCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateSkillCommand, int>
{
    public async Task<int> Handle(CreateSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = new Skill
        {
            Name = request.Name,
            Category = request.Category,
            ProficiencyLevel = request.ProficiencyLevel,
            IconUrl = request.IconUrl,
            DisplayOrder = request.DisplayOrder,
        };

        context.Skills.Add(skill);
        await context.SaveChangesAsync(cancellationToken);

        return skill.Id;
    }
}
