using FluentValidation;

namespace Portfolio.Application.Features.Skills.Commands.UpdateSkill;

public class UpdateSkillCommandValidator : AbstractValidator<UpdateSkillCommand>
{
    public UpdateSkillCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0);

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Category)
            .IsInEnum();

        RuleFor(command => command.ProficiencyLevel)
            .InclusiveBetween(1, 5);
    }
}
