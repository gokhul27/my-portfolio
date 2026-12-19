using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Features.Projects.Dtos;

namespace Portfolio.Application.Features.Projects.Queries.GetProjectById;

public record GetProjectByIdQuery(int Id) : IRequest<ProjectDto>;
