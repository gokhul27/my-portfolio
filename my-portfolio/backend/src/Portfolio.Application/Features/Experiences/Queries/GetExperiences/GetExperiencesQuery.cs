using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Features.Experiences.Dtos;

namespace Portfolio.Application.Features.Experiences.Queries.GetExperiences;

public record GetExperiencesQuery : IRequest<IReadOnlyCollection<ExperienceDto>>;
