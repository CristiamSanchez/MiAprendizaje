using Microsoft.AspNetCore.Mvc;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Shared.Responses;
using MediatR;
using MiAprendizaje.Application.Features.Clientes.Commands.CreateCliente;
using MiAprendizaje.Application.Features.Clientes.Queries.GetClientes;
using Microsoft.AspNetCore.Authorization;

namespace MiAprendizaje.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IClienteService _clienteService;

   public ClientesController(IMediator mediator, IClienteService clienteService)
    {
        _mediator = mediator;
        _clienteService = clienteService;
    }

    [HttpGet]

    public async Task<IActionResult> ObtenerTodos()
    {

        var response = await _mediator.Send(new GetClientesQuery());

        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var response = await _clienteService.ObtenerPorIdAsync(id);

         if (response is null)
            {
                return NotFound(ApiResponse<ClienteResponseDto>.Fail(
                    "Cliente no encontrado.",
                    404));
            }

            return Ok(ApiResponse<ClienteResponseDto>.Ok(
                response,
                "Cliente obtenido correctamente."));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ClienteCreateDto request)
    {
        var response = await _mediator.Send(new CreateClienteCommand(request));

        if (!response.Success)
            return StatusCode(response.StatusCode, response);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.Data!.Id },
            response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, ClienteUpdateDto request)
    {
        var response = await _clienteService.ActualizarAsync(id, request);

        if (!response.Success)
            return StatusCode(response.StatusCode, response);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _clienteService.EliminarAsync(id);

           if (!eliminado)
            {
                return NotFound(ApiResponse<string>.Fail(
                    "Cliente no encontrado.",
                    404));
            }

            return Ok(ApiResponse<string>.Ok(
                "Cliente eliminado correctamente.",
                "Cliente eliminado correctamente."));
    }
}