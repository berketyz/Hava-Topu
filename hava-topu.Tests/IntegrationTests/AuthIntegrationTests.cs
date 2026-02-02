using FluentAssertions;
using hava_topu.API.Models;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace hava_topu.Tests.IntegrationTests;

public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_Should_Create_User_And_Return_Ok()
    {
        // Arrange
        var request = new RegisterRequest 
        { 
            Username = "testuser", 
            Password = "StrongPassword123!" 
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
        
        var content = await response.Content.ReadFromJsonAsync<AuthResponse>();
        content.Should().NotBeNull();
        content!.Token.Should().NotBeNullOrEmpty();
        content.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task Login_Should_Return_Token_With_Valid_Credentials()
    {
        // Arrange
        var registerRequest = new RegisterRequest 
        { 
            Username = "loginuser", 
            Password = "StrongPassword123!" 
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new LoginRequest 
        { 
            Username = "loginuser", 
            Password = "StrongPassword123!" 
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadFromJsonAsync<AuthResponse>();
        content.Should().NotBeNull();
        content!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_Should_Return_Unauthorized_With_Invalid_Credentials()
    {
         // Arrange
        var registerRequest = new RegisterRequest 
        { 
            Username = "failuser", 
            Password = "StrongPassword123!" 
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new LoginRequest 
        { 
            Username = "failuser", 
            Password = "WrongPassword" 
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
