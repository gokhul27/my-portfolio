namespace Portfolio.Application.Features.Experiences.Dtos;

public class ExperienceDto
{
    public int Id { get; init; }

    public string CompanyName { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public string? Location { get; init; }

    public DateOnly StartDate { get; init; }

    public DateOnly? EndDate { get; init; }

    public string Description { get; init; } = string.Empty;

    public int DisplayOrder { get; init; }

    public bool IsCurrent { get; init; }
}
