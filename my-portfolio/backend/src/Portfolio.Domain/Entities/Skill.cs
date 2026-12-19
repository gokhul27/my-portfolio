using Portfolio.Domain.Common;
using Portfolio.Domain.Enums;

namespace Portfolio.Domain.Entities;

public class Skill : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public SkillCategory Category { get; set; }

    public int ProficiencyLevel { get; set; }

    public string? IconUrl { get; set; }

    public int DisplayOrder { get; set; }
}
