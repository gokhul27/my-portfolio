using Portfolio.Domain.Common;

namespace Portfolio.Domain.Entities;

public class Technology : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? IconUrl { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
