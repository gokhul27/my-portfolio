using Portfolio.Domain.Common;

namespace Portfolio.Domain.Entities;

public class Experience : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string? Location { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string Description { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsCurrent => EndDate is null;
}
