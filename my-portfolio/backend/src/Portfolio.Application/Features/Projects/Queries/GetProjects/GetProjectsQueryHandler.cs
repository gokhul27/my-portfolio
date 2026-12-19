using Mapster;
using Portfolio.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Features.Projects.Dtos;

namespace Portfolio.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProjectsQuery, IReadOnlyCollection<ProjectDto>>
{
    public async Task<IReadOnlyCollection<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Projects
            .Include(project => project.Technologies)
            .OrderBy(project => project.DisplayOrder)
            .AsQueryable();

        if (request.FeaturedOnly == true)
        {
            query = query.Where(project => project.IsFeatured);
        }

        var projects = await query.ToListAsync(cancellationToken);

        return projects.Adapt<List<ProjectDto>>();
    }
}
