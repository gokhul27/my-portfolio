namespace Portfolio.Application.Features.Projects.Dtos;

public class ProjectDto
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Slug { get; init; } = string.Empty;

    public string ShortDescription { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string? ImageUrl { get; init; }

    public string? RepositoryUrl { get; init; }

    public string? LiveUrl { get; init; }

    public int DisplayOrder { get; init; }

    public bool IsFeatured { get; init; }

    public IEnumerable<string> Technologies { get; init; } = [];
}
