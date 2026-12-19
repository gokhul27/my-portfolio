using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Experiences.Commands.UpdateExperience;

public record UpdateExperienceCommand(
    int Id,
    string CompanyName,
    string Role,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Description,
    int DisplayOrder) : IRequest;
