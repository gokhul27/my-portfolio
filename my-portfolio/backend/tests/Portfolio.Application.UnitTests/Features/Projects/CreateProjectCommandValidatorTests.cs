using FluentAssertions;
using Portfolio.Application.Features.Projects.Commands.CreateProject;

namespace Portfolio.Application.UnitTests.Features.Projects;

public class CreateProjectCommandValidatorTests
{
    private readonly CreateProjectCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        var command = new CreateProjectCommand(
            Title: "My Project",
            Slug: "my-project",
            ShortDescription: "A short description",
            Description: "A longer description",
            ImageUrl: null,
            RepositoryUrl: null,
            LiveUrl: null,
            DisplayOrder: 1,
            IsFeatured: false,
            Technologies: ["C#", "Angular"]);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("Invalid Slug")]
    [InlineData("UPPERCASE")]
    [InlineData("trailing-")]
    public void Validate_WithInvalidSlug_ShouldHaveError(string slug)
    {
        var command = new CreateProjectCommand(
            Title: "My Project",
            Slug: slug,
            ShortDescription: "A short description",
            Description: "A longer description",
            ImageUrl: null,
            RepositoryUrl: null,
            LiveUrl: null,
            DisplayOrder: 1,
            IsFeatured: false,
            Technologies: []);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateProjectCommand.Slug));
    }

    [Fact]
    public void Validate_WithEmptyTitle_ShouldHaveError()
    {
        var command = new CreateProjectCommand(
            Title: string.Empty,
            Slug: "valid-slug",
            ShortDescription: "A short description",
            Description: "A longer description",
            ImageUrl: null,
            RepositoryUrl: null,
            LiveUrl: null,
            DisplayOrder: 1,
            IsFeatured: false,
            Technologies: []);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateProjectCommand.Title));
    }
}
