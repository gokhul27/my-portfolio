using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;

namespace Portfolio.Application.Features.Experiences.Commands.DeleteExperience;

public class DeleteExperienceCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteExperienceCommand>
{
    public async Task<Unit> Handle(DeleteExperienceCommand request, CancellationToken cancellationToken)
    {
        var experience = await context.Experiences.FindAsync([request.Id], cancellationToken);

        if (experience is null)
        {
            throw new NotFoundException(nameof(Experience), request.Id);
        }

        context.Experiences.Remove(experience);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
