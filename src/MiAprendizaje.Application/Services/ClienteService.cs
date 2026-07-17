using AutoMapper;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;
using FluentValidation;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ClienteCreateDto> _createValidator;
    private readonly IValidator<ClienteUpdateDto> _updateValidator;
    private readonly IAuditoriaService _auditoriaService;

    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(
        IClienteRepository clienteRepository,
        IMapper mapper,
        IValidator<ClienteCreateDto> createValidator,
        IValidator<ClienteUpdateDto> updateValidator,
        IAuditoriaService auditoriaService,
        IUnitOfWork unitOfWork)
    {
        _clienteRepository = clienteRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _auditoriaService = auditoriaService;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ClienteResponseDto>> ObtenerTodosAsync()
    {
        var clientes = await _clienteRepository.ObtenerTodosAsync();
        return _mapper.Map<List<ClienteResponseDto>>(clientes);
    }

    public async Task<ClienteResponseDto?> ObtenerPorIdAsync(int id)
    {
        var cliente = await _clienteRepository.ObtenerPorIdAsync(id);

        if (cliente is null)
            return null;

        return _mapper.Map<ClienteResponseDto>(cliente);
    }

    public async Task<ApiResponse<ClienteResponseDto>> CrearAsync(ClienteCreateDto request)
    {
        var validationResult = await _createValidator.ValidateAsync(request);

        Console.WriteLine($"VALIDACION CLIENTE: {validationResult.IsValid}");

        if (!validationResult.IsValid)
        {
            var errores = validationResult.Errors
                .Select(x => x.ErrorMessage)
                .ToList();

            return ApiResponse<ClienteResponseDto>.Fail(
                "Error de validación.",
                400,
                errores);
        }

        var existeIdentidad = await _clienteRepository.ExisteIdentidadAsync(request.Identidad);

        if (existeIdentidad)
        {
            return ApiResponse<ClienteResponseDto>.Fail(
                "Ya existe un cliente con esa identidad.",
                400,
                new List<string> { "La identidad debe ser única." });
        }

        var cliente = _mapper.Map<Cliente>(request);
        var nuevoCliente = await _clienteRepository.CrearAsync(cliente);
        var response = _mapper.Map<ClienteResponseDto>(nuevoCliente);

        return ApiResponse<ClienteResponseDto>.Created(
            response,
            "Cliente creado correctamente.");
    }
    public async Task<ApiResponse<string>> ActualizarAsync(
        int id,
        ClienteUpdateDto request)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            var errores = validationResult.Errors
                .Select(x => x.ErrorMessage)
                .ToList();

            return ApiResponse<string>.Fail(
                "Error de validación.",
                400,
                errores);
        }

        var clienteExistente =
            await _clienteRepository.ObtenerPorIdAsync(id);

        if (clienteExistente is null)
        {
            return ApiResponse<string>.Fail(
                "Cliente no encontrado.",
                404);
        }

        var datosAnteriores = new
        {
            clienteExistente.Id,
            clienteExistente.Nombre,
            clienteExistente.Identidad,
            clienteExistente.FechaCreacion
        };

        _mapper.Map(request, clienteExistente);

        /*
        * El repositorio solo marca la entidad como modificada.
        * Ya no debe ejecutar SaveChangesAsync.
        */
        await _clienteRepository.ActualizarAsync(
            clienteExistente);

        /*
        * Auditoría también queda pendiente.
        */
        await _auditoriaService.RegistrarAsync(
            accion: "ACTUALIZAR",
            entidad: "Cliente",
            entidadId: clienteExistente.Id.ToString(),
            datosAnteriores: datosAnteriores,
            datosNuevos: new
            {
                clienteExistente.Id,
                clienteExistente.Nombre,
                clienteExistente.Identidad,
                clienteExistente.FechaCreacion
            });

        /*
        * Un solo SaveChangesAsync guarda ambos cambios.
        */
        await _unitOfWork.CommitAsync();

        return ApiResponse<string>.Ok(
            "Cliente actualizado correctamente.",
            "Cliente actualizado correctamente.");
    }
   public async Task<bool> EliminarAsync(int id)
    {
        var cliente =
            await _clienteRepository.ObtenerPorIdAsync(id);

        if (cliente is null)
            return false;

        var datosAnteriores = new
        {
            cliente.Id,
            cliente.Nombre,
            cliente.Identidad,
            cliente.FechaCreacion
        };

        /*
        * El repositorio marca la entidad para eliminación,
        * pero todavía no se guarda.
        */
        await _clienteRepository.EliminarAsync(cliente);

        /*
        * La auditoría también se agrega al mismo DbContext.
        */
        await _auditoriaService.RegistrarAsync(
            accion: "ELIMINAR",
            entidad: "Cliente",
            entidadId: cliente.Id.ToString(),
            datosAnteriores: datosAnteriores);

        /*
        * Aquí se eliminan el cliente y se guarda
        * la auditoría en la misma operación.
        */
        await _unitOfWork.CommitAsync();

        return true;
    }
}