using MediatR;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Features.Clientes.Queries.GetClientes;

public record GetClientesQuery()
    : IRequest<ApiResponse<List<ClienteResponseDto>>>;