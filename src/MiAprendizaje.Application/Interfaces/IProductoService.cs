using MiAprendizaje.Application.DTOs.Productos;
using MiAprendizaje.Shared.Responses;


namespace MiAprendizaje.Application.Interfaces;


public interface IProductoService
{
    Task<List<ProductoResponseDto>> ObtenerTodosAsync();

    Task<ProductoResponseDto?> ObtenerPorIdAsync(int id);

    Task<ApiResponse<ProductoResponseDto>> CrearAsync(
        ProductoCreateDto request);

    Task<ApiResponse<string>> ActualizarAsync(
        int id,
        ProductoUpdateDto request);

    Task<bool> EliminarAsync(int id);
    
}