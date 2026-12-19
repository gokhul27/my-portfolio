using Portfolio.Application.Common.Messaging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;
using Portfolio.Domain.Exceptions;

namespace Portfolio.Application.Features.Skills.Commands.DeleteSkill;

public class DeleteSkillCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteSkillCommand>
{
    public async Task<Unit> Handle(DeleteSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = await context.Skills.FindAsync([request.Id], cancellationToken);

        if (skill is null)
        {
            throw new NotFoundException(nameof(Skill), request.Id);
        }

        context.Skills.Remove(skill);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
