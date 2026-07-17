using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Interfaces;

public interface IClienteService
{
    Task<List<ClienteResponseDto>> ObtenerTodosAsync();

    Task<ClienteResponseDto?> ObtenerPorIdAsync(int id);

    Task<ApiResponse<ClienteResponseDto>> CrearAsync(ClienteCreateDto request);
    Task<ApiResponse<string>> ActualizarAsync(int id, ClienteUpdateDto request);
    
/*     Task<ClienteResponseDto> CrearAsync(ClienteCreateDto request);

    Task<bool> ActualizarAsync(int id, ClienteUpdateDto request); */

    Task<bool> EliminarAsync(int id);
}