using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Experiences.Commands.DeleteExperience;

public record DeleteExperienceCommand(int Id) : IRequest;
