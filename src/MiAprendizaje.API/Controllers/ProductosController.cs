using Microsoft.AspNetCore.Mvc;
using MiAprendizaje.Application.DTOs.Productos;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Shared.Responses;


namespace MiAprendizaje.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var response = await _productoService.ObtenerTodosAsync();
        //return Ok(response);
        return Ok(ApiResponse<List<ProductoResponseDto>>.Ok(response,
                "Productos obtenidos correctamente"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var response = await _productoService.ObtenerPorIdAsync(id);

            if (response is null)
            {
                return NotFound(ApiResponse<ProductoResponseDto>.Fail(
                    "Cliente no encontrado.",
                    404));
            }
            return Ok(ApiResponse<ProductoResponseDto>.Ok(
                response,
                "Cliente obtenido correctamente."));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        ProductoCreateDto request)
    {
        var response =
            await _productoService.CrearAsync(request);

        if (!response.Success)
            return StatusCode(
                response.StatusCode,
                response);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.Data!.Id },
            response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ProductoUpdateDto request)
    {
        var response = await _productoService.ActualizarAsync(id, request);

        if (!response.Success)
            return StatusCode(response.StatusCode, response);

        return Ok(response);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _productoService.EliminarAsync(id);

        if (!eliminado)
        {
            return NotFound(ApiResponse<string>.Fail(
                "Producto no encontrado.",
                404));
        }
        return Ok(ApiResponse<string>.Ok(
            "Producto eliminado correctamente.",
            "Producto eliminado correctamente."));
    }
}