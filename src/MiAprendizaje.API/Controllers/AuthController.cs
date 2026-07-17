using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiAprendizaje.Application.DTOs.Auth;
using MiAprendizaje.Application.Interfaces;

namespace MiAprendizaje.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(
        RegisterDto request)
    {
        var response = await _authService.RegistrarAsync(
            request,
            ObtenerIp());

        return StatusCode(response.StatusCode, response);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto request)
    {
        var response = await _authService.LoginAsync(
            request,
            ObtenerIp());

        return StatusCode(response.StatusCode, response);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> RenovarToken(
        RefreshTokenDto request)
    {
        var response = await _authService.RenovarTokenAsync(
            request,
            ObtenerIp());

        return StatusCode(response.StatusCode, response);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        RevokeTokenDto request)
    {
        var response = await _authService.RevocarTokenAsync(
            request,
            ObtenerIp());

        return StatusCode(response.StatusCode, response);
    }

    private string? ObtenerIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }
}