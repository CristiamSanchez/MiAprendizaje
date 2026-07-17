using System.Net;
using System.Net.Http.Json;
using MiAprendizaje.API.Tests.Infrastructure;
using MiAprendizaje.Application.DTOs.Auth;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.API.Tests.Controllers;

public class AuthControllerTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(
        CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_UsuarioInexistente_DebeDevolver401()
    {
        // Arrange
        var request = new LoginDto
        {
            Email = "noexiste@prueba.com",
            Password = "Prueba#2026"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/Auth/login",
            request);

        var contenido =
            await response.Content
                .ReadFromJsonAsync<
                    ApiResponse<AuthResponseDto>>();

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);

        Assert.NotNull(contenido);
        Assert.False(contenido.Success);
        Assert.Equal(
            "Credenciales incorrectas.",
            contenido.Message);
    }
}