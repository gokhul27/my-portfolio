using FluentValidation;

namespace Portfolio.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(command => command.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(command => command.Slug)
            .NotEmpty()
            .MaximumLength(150)
            .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase, alphanumeric and hyphen-separated.");

        RuleFor(command => command.ShortDescription)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(command => command.Description)
            .NotEmpty();

        RuleFor(command => command.ImageUrl)
            .MaximumLength(2048);

        RuleFor(command => command.RepositoryUrl)
            .MaximumLength(2048);

        RuleFor(command => command.LiveUrl)
            .MaximumLength(2048);
    }
}
