
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProductManagement.Tests;

public class ProductApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Api_Application_Should_Start()
    {
        // Act
        var response = await _client.GetAsync("/swagger/index.html");

        // Assert
        Assert.True(
            response.IsSuccessStatusCode ||
            (int)response.StatusCode == 404 ||
            (int)response.StatusCode == 401);
    }

    [Fact]
    public async Task Products_Without_Token_Should_Return_Unauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/Products");

        // Assert
        Assert.Equal(
            System.Net.HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
}
