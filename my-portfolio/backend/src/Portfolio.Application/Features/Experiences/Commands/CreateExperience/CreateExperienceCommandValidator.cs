using FluentValidation;

namespace Portfolio.Application.Features.Experiences.Commands.CreateExperience;

public class CreateExperienceCommandValidator : AbstractValidator<CreateExperienceCommand>
{
    public CreateExperienceCommandValidator()
    {
        RuleFor(command => command.CompanyName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(command => command.Role)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(command => command.Description)
            .NotEmpty();

        RuleFor(command => command.EndDate)
            .GreaterThanOrEqualTo(command => command.StartDate)
            .When(command => command.EndDate is not null)
            .WithMessage("End date must be on or after the start date.");
    }
}
