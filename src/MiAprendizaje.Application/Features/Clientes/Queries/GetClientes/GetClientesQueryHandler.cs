using AutoMapper;
using MediatR;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Shared.Responses;


namespace MiAprendizaje.Application.Features.Clientes.Queries.GetClientes;

public class GetClientesQueryHandler
    : IRequestHandler<GetClientesQuery, ApiResponse<List<ClienteResponseDto>>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IMapper _mapper;

    public GetClientesQueryHandler(
        IClienteRepository clienteRepository,
        IMapper mapper)
    {
        _clienteRepository = clienteRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<ClienteResponseDto>>> Handle(
        GetClientesQuery query,
        CancellationToken cancellationToken)
    {
        var clientes = await _clienteRepository.ObtenerTodosAsync();

        var response = _mapper.Map<List<ClienteResponseDto>>(clientes);

        return ApiResponse<List<ClienteResponseDto>>.Ok(
            response,
            "Clientes obtenidos correctamente.");
    }
}