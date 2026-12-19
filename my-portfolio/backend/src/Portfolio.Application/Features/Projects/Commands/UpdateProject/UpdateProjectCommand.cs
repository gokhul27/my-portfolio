using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(
    int Id,
    string Title,
    string Slug,
    string ShortDescription,
    string Description,
    string? ImageUrl,
    string? RepositoryUrl,
    string? LiveUrl,
    int DisplayOrder,
    bool IsFeatured,
    IReadOnlyCollection<string> Technologies) : IRequest;
