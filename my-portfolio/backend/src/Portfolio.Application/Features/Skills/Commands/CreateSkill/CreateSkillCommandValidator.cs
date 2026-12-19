using FluentValidation;

namespace Portfolio.Application.Features.Skills.Commands.CreateSkill;

public class CreateSkillCommandValidator : AbstractValidator<CreateSkillCommand>
{
    public CreateSkillCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Category)
            .IsInEnum();

        RuleFor(command => command.ProficiencyLevel)
            .InclusiveBetween(1, 5);
    }
}
