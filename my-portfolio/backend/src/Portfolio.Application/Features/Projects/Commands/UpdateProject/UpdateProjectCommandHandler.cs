using Portfolio.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;

namespace Portfolio.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateProjectCommand>
{
    public async Task<Unit> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await context.Projects
            .Include(p => p.Technologies)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (project is null)
        {
            throw new NotFoundException(nameof(Project), request.Id);
        }

        project.Title = request.Title;
        project.Slug = request.Slug;
        project.ShortDescription = request.ShortDescription;
        project.Description = request.Description;
        project.ImageUrl = request.ImageUrl;
        project.RepositoryUrl = request.RepositoryUrl;
        project.LiveUrl = request.LiveUrl;
        project.DisplayOrder = request.DisplayOrder;
        project.IsFeatured = request.IsFeatured;
        project.UpdatedAtUtc = DateTime.UtcNow;
        project.Technologies = await ResolveTechnologiesAsync(request.Technologies, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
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
