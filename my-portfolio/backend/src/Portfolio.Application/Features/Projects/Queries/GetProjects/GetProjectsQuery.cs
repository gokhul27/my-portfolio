using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Features.Projects.Dtos;

namespace Portfolio.Application.Features.Projects.Queries.GetProjects;

public record GetProjectsQuery(bool? FeaturedOnly = null) : IRequest<IReadOnlyCollection<ProjectDto>>;
