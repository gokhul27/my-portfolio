using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;

namespace Portfolio.Application.Features.Experiences.Commands.UpdateExperience;

public class UpdateExperienceCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateExperienceCommand>
{
    public async Task<Unit> Handle(UpdateExperienceCommand request, CancellationToken cancellationToken)
    {
        var experience = await context.Experiences.FindAsync([request.Id], cancellationToken);

        if (experience is null)
        {
            throw new NotFoundException(nameof(Experience), request.Id);
        }

        experience.CompanyName = request.CompanyName;
        experience.Role = request.Role;
        experience.Location = request.Location;
        experience.StartDate = request.StartDate;
        experience.EndDate = request.EndDate;
        experience.Description = request.Description;
        experience.DisplayOrder = request.DisplayOrder;
        experience.UpdatedAtUtc = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
