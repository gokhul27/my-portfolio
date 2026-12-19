using Portfolio.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateProjectCommand, int>
{
    public async Task<int> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var technologies = await ResolveTechnologiesAsync(request.Technologies, cancellationToken);

        var project = new Project
        {
            Title = request.Title,
            Slug = request.Slug,
            ShortDescription = request.ShortDescription,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            RepositoryUrl = request.RepositoryUrl,
            LiveUrl = request.LiveUrl,
            DisplayOrder = request.DisplayOrder,
            IsFeatured = request.IsFeatured,
            Technologies = technologies,
        };

        context.Projects.Add(project);
        await context.SaveChangesAsync(cancellationToken);

        return project.Id;
    }

    private async Task<List<Technology>> ResolveTechnologiesAsync(IReadOnlyCollection<string> names, CancellationToken cancellationToken)
    {
        var normalizedNames = names.Select(name => name.Trim()).Where(name => name.Length > 0).Distinct().ToList();

        var existing = await context.Technologies
            .Where(technology => normalizedNames.Contains(technology.Name))
            .ToListAsync(cancellationToken);

        var missingNames = normalizedNames.Except(existing.Select(technology => technology.Name));
        var created = missingNames.Select(name => new Technology { Name = name }).ToList();

        context.Technologies.AddRange(created);

        return [.. existing, .. created];
    }
}
