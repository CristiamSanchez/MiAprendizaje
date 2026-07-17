using System.Security.Claims;
using MiAprendizaje.Application.Interfaces;

namespace MiAprendizaje.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpContext? Context =>
        _httpContextAccessor.HttpContext;

    public string? UsuarioId =>
        Context?.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

    public string NombreUsuario =>
        Context?.User.Identity?.Name
        ?? Context?.User.FindFirstValue(ClaimTypes.Email)
        ?? "ANONIMO";

    public string? DireccionIp =>
        Context?.Connection.RemoteIpAddress?.ToString();

    public string? MetodoHttp =>
        Context?.Request.Method;

    public string? Ruta =>
        Context?.Request.Path.Value;

    public bool EstaAutenticado =>
        Context?.User.Identity?.IsAuthenticated == true;
}