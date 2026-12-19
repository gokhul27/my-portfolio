using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace Portfolio.Api.IntegrationTests.Controllers;

public class ProjectsControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task GetAll_WithoutAuthentication_ReturnsOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/projects");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_WithoutAuthentication_ReturnsUnauthorized()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/projects", new
        {
            title = "Test",
            slug = "test",
            shortDescription = "short",
            description = "long",
            displayOrder = 1,
            isFeatured = false,
            technologies = Array.Empty<string>(),
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
