using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Experiences.Commands.CreateExperience;

public record CreateExperienceCommand(
    string CompanyName,
    string Role,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Description,
    int DisplayOrder) : IRequest<int>;
