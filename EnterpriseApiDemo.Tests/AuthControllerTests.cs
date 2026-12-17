using EnterpriseApiDemo.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace EnterpriseApiDemo.Tests;

public class AuthControllerTests
{
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        // Mock in-memory configuration for JWT settings
        var inMemorySettings = new Dictionary<string, string?>
        {
            {"Jwt:Key", "SuperSecretTestKey_AtLeast32CharactersLong!"},
            {"Jwt:Issuer", "EnterpriseApi"},
            {"Jwt:Audience", "EnterpriseClients"}
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _controller = new AuthController(configuration);
    }

    [Fact]
    public void Login_WithValidUsername_ReturnsOkWithToken()
    {
        // Act
        var result = _controller.Login("Clinician");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Login_WithEmptyOrWhitespaceUsername_ReturnsUnauthorized(string invalidUsername)
    {
        // Act
        var result = _controller.Login(invalidUsername);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
    }
}
