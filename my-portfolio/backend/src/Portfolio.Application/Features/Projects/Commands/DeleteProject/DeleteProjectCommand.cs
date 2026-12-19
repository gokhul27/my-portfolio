using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(int Id) : IRequest;
