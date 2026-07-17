using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiAprendizaje.Application.Interfaces;

namespace MiAprendizaje.API.Controllers;

[Authorize(Policy = "SoloAdministradores")]
[ApiController]
[Route("api/[controller]")]
public class AuditoriasController : ControllerBase
{
    private readonly IAuditoriaService _auditoriaService;

    public AuditoriasController(
        IAuditoriaService auditoriaService)
    {
        _auditoriaService = auditoriaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas(
        CancellationToken cancellationToken)
    {
        var response =
            await _auditoriaService.ObtenerTodasAsync(
                cancellationToken);

        return StatusCode(
            response.StatusCode,
            response);
    }
}