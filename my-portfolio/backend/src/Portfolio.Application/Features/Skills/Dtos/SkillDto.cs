using Portfolio.Domain.Enums;

namespace Portfolio.Application.Features.Skills.Dtos;

public class SkillDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public SkillCategory Category { get; init; }

    public int ProficiencyLevel { get; init; }

    public string? IconUrl { get; init; }

    public int DisplayOrder { get; init; }
}
