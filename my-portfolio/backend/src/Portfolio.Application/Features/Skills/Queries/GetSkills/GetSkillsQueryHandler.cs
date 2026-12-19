using Mapster;
using Portfolio.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Features.Skills.Dtos;

namespace Portfolio.Application.Features.Skills.Queries.GetSkills;

public class GetSkillsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSkillsQuery, IReadOnlyCollection<SkillDto>>
{
    public async Task<IReadOnlyCollection<SkillDto>> Handle(GetSkillsQuery request, CancellationToken cancellationToken)
    {
        var skills = await context.Skills
            .OrderBy(skill => skill.Category)
            .ThenBy(skill => skill.DisplayOrder)
            .ToListAsync(cancellationToken);

        return skills.Adapt<List<SkillDto>>();
    }
}
