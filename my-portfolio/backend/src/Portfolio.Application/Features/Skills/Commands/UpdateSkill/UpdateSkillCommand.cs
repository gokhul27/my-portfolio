using Portfolio.Application.Common.Messaging;
using Portfolio.Domain.Enums;

namespace Portfolio.Application.Features.Skills.Commands.UpdateSkill;

public record UpdateSkillCommand(
    int Id,
    string Name,
    SkillCategory Category,
    int ProficiencyLevel,
    string? IconUrl,
    int DisplayOrder) : IRequest;
