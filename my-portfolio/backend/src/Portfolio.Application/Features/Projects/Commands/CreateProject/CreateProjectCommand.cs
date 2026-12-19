using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Title,
    string Slug,
    string ShortDescription,
    string Description,
    string? ImageUrl,
    string? RepositoryUrl,
    string? LiveUrl,
    int DisplayOrder,
    bool IsFeatured,
    IReadOnlyCollection<string> Technologies) : IRequest<int>;
