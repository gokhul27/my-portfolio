using FluentValidation;

namespace Portfolio.Application.Features.Experiences.Commands.UpdateExperience;

public class UpdateExperienceCommandValidator : AbstractValidator<UpdateExperienceCommand>
{
    public UpdateExperienceCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0);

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
