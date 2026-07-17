using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiAprendizaje.Application.DTOs.Usuarios;
using MiAprendizaje.Application.Interfaces;

namespace MiAprendizaje.API.Controllers;

[Authorize(Policy = "SoloAdministradores")]
[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var response =
            await _usuarioService.ObtenerTodosAsync();

        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{usuarioId}")]
    public async Task<IActionResult> ObtenerPorId(
        string usuarioId)
    {
        var response =
            await _usuarioService.ObtenerPorIdAsync(usuarioId);

        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("asignar-rol")]
    public async Task<IActionResult> AsignarRol(
        CambiarRolDto request)
    {
        var response =
            await _usuarioService.AsignarRolAsync(request);

        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("quitar-rol")]
    public async Task<IActionResult> QuitarRol(
        CambiarRolDto request)
    {
        var response =
            await _usuarioService.QuitarRolAsync(request);

        return StatusCode(response.StatusCode, response);
    }
}