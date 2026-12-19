using Portfolio.Application.Common.Messaging;

namespace Portfolio.Application.Features.Skills.Commands.DeleteSkill;

public record DeleteSkillCommand(int Id) : IRequest;
