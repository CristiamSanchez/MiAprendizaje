using System.Net;
using MiAprendizaje.API.Tests.Infrastructure;

namespace MiAprendizaje.API.Tests.Controllers;

public class ProductosControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductosControllerTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ObtenerTodos_SinJwt_DebeDevolver401()
    {
        // Act
        var response =
            await _client.GetAsync("/api/Productos");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
}