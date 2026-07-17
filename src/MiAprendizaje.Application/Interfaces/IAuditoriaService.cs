using MiAprendizaje.Application.DTOs.Auditorias;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Interfaces;

public interface IAuditoriaService
{
    Task RegistrarAsync(
        string accion,
        string entidad,
        string? entidadId = null,
        object? datosAnteriores = null,
        object? datosNuevos = null,
        CancellationToken cancellationToken = default);

    Task<ApiResponse<List<AuditoriaResponseDto>>> ObtenerTodasAsync(
        CancellationToken cancellationToken = default);
}