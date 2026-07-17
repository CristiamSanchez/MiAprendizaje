using MiAprendizaje.Application.DTOs.Usuarios;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Interfaces;

public interface IUsuarioService
{
    Task<ApiResponse<List<UsuarioResponseDto>>> ObtenerTodosAsync();

    Task<ApiResponse<UsuarioResponseDto>> ObtenerPorIdAsync(
        string usuarioId);

    Task<ApiResponse<string>> AsignarRolAsync(
        CambiarRolDto request);

    Task<ApiResponse<string>> QuitarRolAsync(
        CambiarRolDto request);
}