using AutoMapper; 
using MediatR;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;
using MiAprendizaje.Shared.Responses;


namespace MiAprendizaje.Application.Features.Clientes.Commands.CreateCliente;

public class CreateClienteCommandHandler
    : IRequestHandler<CreateClienteCommand, ApiResponse<ClienteResponseDto>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IMapper _mapper;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditoriaService _auditoriaService;

    public CreateClienteCommandHandler(
        IClienteRepository clienteRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        IAuditoriaService auditoriaService)
    {
        _clienteRepository = clienteRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _auditoriaService = auditoriaService;
    }
    public async Task<ApiResponse<ClienteResponseDto>> Handle(
        CreateClienteCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;

        var existeIdentidad =
            await _clienteRepository.ExisteIdentidadAsync(
                request.Identidad);

        if (existeIdentidad)
        {
            return ApiResponse<ClienteResponseDto>.Fail(
                "Ya existe un cliente con esa identidad.",
                400,
                new List<string>
                {
                    "La identidad debe ser única."
                });
        }

        var cliente = _mapper.Map<Cliente>(request);

        var nuevoCliente =
            await _clienteRepository.CrearAsync(cliente);

        /*
        * Todavía no usamos nuevoCliente.Id aquí,
        * porque SQL Server lo genera al ejecutar CommitAsync.
        */
        await _auditoriaService.RegistrarAsync(
            accion: "CREAR",
            entidad: "Cliente",
            datosNuevos: new
            {
                nuevoCliente.Nombre,
                nuevoCliente.Identidad,
                nuevoCliente.FechaCreacion
            },
            cancellationToken: cancellationToken);

        /*
        * Aquí se guardan juntos:
        * - Cliente
        * - Auditoría
        */
        await _unitOfWork.CommitAsync(cancellationToken);

        /*
        * Después del commit, EF Core ya actualizó
        * nuevoCliente.Id con el Id generado por SQL Server.
        */
        var response =
            _mapper.Map<ClienteResponseDto>(nuevoCliente);

        return ApiResponse<ClienteResponseDto>.Created(
            response,
            "Cliente creado correctamente.");
    }
}