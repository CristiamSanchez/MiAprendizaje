namespace MiAprendizaje.Application.Interfaces;

public interface ICurrentUserService
{
    string? UsuarioId { get; }
    string NombreUsuario { get; }
    string? DireccionIp { get; }
    string? MetodoHttp { get; }
    string? Ruta { get; }
    bool EstaAutenticado { get; }
}