using Mapster;
using Portfolio.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Features.Experiences.Dtos;

namespace Portfolio.Application.Features.Experiences.Queries.GetExperiences;

public class GetExperiencesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetExperiencesQuery, IReadOnlyCollection<ExperienceDto>>
{
    public async Task<IReadOnlyCollection<ExperienceDto>> Handle(GetExperiencesQuery request, CancellationToken cancellationToken)
    {
        var experiences = await context.Experiences
            .OrderByDescending(experience => experience.StartDate)
            .ThenBy(experience => experience.DisplayOrder)
            .ToListAsync(cancellationToken);

        return experiences.Adapt<List<ExperienceDto>>();
    }
}
