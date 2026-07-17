using MiAprendizaje.Application.DTOs.Productos;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;
using AutoMapper;
using FluentValidation;
using MiAprendizaje.Shared.Responses;


namespace MiAprendizaje.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _productoRepository;
    private readonly IMapper _mapper;
    private readonly IAuditoriaService _auditoriaService;
    private readonly IValidator<ProductoCreateDto> _createValidator;
    private readonly IValidator<ProductoUpdateDto> _updateValidator;
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(
        IProductoRepository productoRepository,
        IMapper mapper,
        IAuditoriaService auditoriaService,
        IValidator<ProductoCreateDto> createValidator,
        IValidator<ProductoUpdateDto> updateValidator,
        IUnitOfWork unitOfWork)
    {
        _productoRepository = productoRepository;
        _mapper = mapper;
        _auditoriaService = auditoriaService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProductoResponseDto>> ObtenerTodosAsync()
    {
        var productos = await _productoRepository.ObtenerTodosAsync();
        return _mapper.Map<List<ProductoResponseDto>>(productos);
    }

    public async Task<ProductoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var producto = await _productoRepository.ObtenerPorIdAsync(id);

        if (producto is null)
            return null;

        return _mapper.Map<ProductoResponseDto>(producto);
    }

    public async Task<ApiResponse<ProductoResponseDto>> CrearAsync(
    ProductoCreateDto request)
    {
        var validationResult =
            await _createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            var errores = validationResult.Errors
                .Select(x => x.ErrorMessage)
                .ToList();

            return ApiResponse<ProductoResponseDto>.Fail(
                "Error de validación.",
                400,
                errores);
        }

        var producto = _mapper.Map<Producto>(request);

        producto.Activo = true;

        var nuevoProducto =
            await _productoRepository.CrearAsync(producto);

        await _auditoriaService.RegistrarAsync(
            accion: "CREAR",
            entidad: "Producto",
            datosNuevos: new
            {
                nuevoProducto.Nombre,
                nuevoProducto.Descripcion,
                nuevoProducto.Precio,
                nuevoProducto.Activo,
                nuevoProducto.FechaCreacion
            });




        await _unitOfWork.CommitAsync();

        var response =
            _mapper.Map<ProductoResponseDto>(nuevoProducto);

        return ApiResponse<ProductoResponseDto>.Created(
            response,
            "Producto creado correctamente.");
    }
    public async Task<ApiResponse<string>> ActualizarAsync(int id, ProductoUpdateDto request)
    {
        var validationResult = await _updateValidator.ValidateAsync(request);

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

        var productoExistente = await _productoRepository.ObtenerPorIdAsync(id);

        if (productoExistente is null)
        {
            return ApiResponse<string>.Fail(
                "Producto no encontrado.",
                404);
        }

        var datosAnteriores = new
        {
            productoExistente.Id,
            productoExistente.Nombre,
            productoExistente.Descripcion,
            productoExistente.Precio,
            productoExistente.Activo,
            productoExistente.FechaCreacion
        };

        _mapper.Map(request, productoExistente);

        await _productoRepository.ActualizarAsync(productoExistente);

        await _auditoriaService.RegistrarAsync(
            accion: "ACTUALIZAR",
            entidad: "Producto",
            entidadId: productoExistente.Id.ToString(),
            datosAnteriores: datosAnteriores,
            datosNuevos: new
            {
                productoExistente.Id,
                productoExistente.Nombre,
                productoExistente.Descripcion,
                productoExistente.Precio,
                productoExistente.Activo,
                productoExistente.FechaCreacion
            });

        return ApiResponse<string>.Ok(
            "Producto actualizado correctamente.",
            "Producto actualizado correctamente.");
    }


    public async Task<bool> EliminarAsync(int id)
    {
        var producto =
            await _productoRepository.ObtenerPorIdAsync(id);

        if (producto is null)
            return false;

        var datosAnteriores = new
        {
            producto.Id,
            producto.Nombre,
            producto.Descripcion,
            producto.Precio,
            producto.Activo,
            producto.FechaCreacion
        };

        // Solo marca el producto para eliminar.
        await _productoRepository.EliminarAsync(producto);

        // Agrega la auditoría al mismo DbContext.
        await _auditoriaService.RegistrarAsync(
            accion: "ELIMINAR",
            entidad: "Producto",
            entidadId: producto.Id.ToString(),
            datosAnteriores: datosAnteriores);

        // Confirma eliminación + auditoría.
        await _unitOfWork.CommitAsync();

        return true;
    }
}