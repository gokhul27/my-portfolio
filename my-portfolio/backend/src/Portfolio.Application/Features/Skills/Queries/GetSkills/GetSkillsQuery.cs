using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Features.Skills.Dtos;

namespace Portfolio.Application.Features.Skills.Queries.GetSkills;

public record GetSkillsQuery : IRequest<IReadOnlyCollection<SkillDto>>;
