using Portfolio.Application.Common.Messaging;
using Portfolio.Domain.Enums;

namespace Portfolio.Application.Features.Skills.Commands.CreateSkill;

public record CreateSkillCommand(
    string Name,
    SkillCategory Category,
    int ProficiencyLevel,
    string? IconUrl,
    int DisplayOrder) : IRequest<int>;
