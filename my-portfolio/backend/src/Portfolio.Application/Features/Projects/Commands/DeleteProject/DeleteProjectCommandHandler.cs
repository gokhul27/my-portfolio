using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;

namespace Portfolio.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteProjectCommand>
{
    public async Task<Unit> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await context.Projects.FindAsync([request.Id], cancellationToken);

        if (project is null)
        {
            throw new NotFoundException(nameof(Project), request.Id);
        }

        context.Projects.Remove(project);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
