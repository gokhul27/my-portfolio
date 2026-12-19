using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features.Experiences.Commands.CreateExperience;

public class CreateExperienceCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateExperienceCommand, int>
{
    public async Task<int> Handle(CreateExperienceCommand request, CancellationToken cancellationToken)
    {
        var experience = new Experience
        {
            CompanyName = request.CompanyName,
            Role = request.Role,
            Location = request.Location,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Description = request.Description,
            DisplayOrder = request.DisplayOrder,
        };

        context.Experiences.Add(experience);
        await context.SaveChangesAsync(cancellationToken);

        return experience.Id;
    }
}
