using MediatR;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Features.Clientes.Commands.CreateCliente;

public record CreateClienteCommand(ClienteCreateDto Request)
    : IRequest<ApiResponse<ClienteResponseDto>>;