using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiAprendizaje.Application.DTOs.Usuarios;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Infrastructure.Identity;

public class UsuarioService : IUsuarioService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsuarioService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<ApiResponse<List<UsuarioResponseDto>>> ObtenerTodosAsync()
    {
        var usuarios = await _userManager.Users
            .OrderBy(x => x.Email)
            .ToListAsync();

        var response = new List<UsuarioResponseDto>();

        foreach (var usuario in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(usuario);

            response.Add(new UsuarioResponseDto
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Activo = usuario.Activo,
                Roles = roles.ToList()
            });
        }

        return ApiResponse<List<UsuarioResponseDto>>.Ok(
            response,
            "Usuarios obtenidos correctamente.");
    }

    public async Task<ApiResponse<UsuarioResponseDto>> ObtenerPorIdAsync(
        string usuarioId)
    {
        var usuario = await _userManager.FindByIdAsync(usuarioId);

        if (usuario is null)
        {
            return ApiResponse<UsuarioResponseDto>.Fail(
                "Usuario no encontrado.",
                404);
        }

        var roles = await _userManager.GetRolesAsync(usuario);

        var response = new UsuarioResponseDto
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Email = usuario.Email ?? string.Empty,
            Activo = usuario.Activo,
            Roles = roles.ToList()
        };

        return ApiResponse<UsuarioResponseDto>.Ok(
            response,
            "Usuario obtenido correctamente.");
    }

    public async Task<ApiResponse<string>> AsignarRolAsync(
        CambiarRolDto request)
    {
        var usuario = await _userManager.FindByIdAsync(
            request.UsuarioId);

        if (usuario is null)
        {
            return ApiResponse<string>.Fail(
                "Usuario no encontrado.",
                404);
        }

        var rolExiste = await _roleManager.RoleExistsAsync(
            request.Rol);

        if (!rolExiste)
        {
            return ApiResponse<string>.Fail(
                "El rol indicado no existe.",
                400);
        }

        var yaTieneRol = await _userManager.IsInRoleAsync(
            usuario,
            request.Rol);

        if (yaTieneRol)
        {
            return ApiResponse<string>.Fail(
                "El usuario ya posee ese rol.",
                400);
        }

        var resultado = await _userManager.AddToRoleAsync(
            usuario,
            request.Rol);

        if (!resultado.Succeeded)
        {
            var errores = resultado.Errors
                .Select(x => x.Description)
                .ToList();

            return ApiResponse<string>.Fail(
                "No fue posible asignar el rol.",
                400,
                errores);
        }

        return ApiResponse<string>.Ok(
            request.Rol,
            "Rol asignado correctamente.");
    }

    public async Task<ApiResponse<string>> QuitarRolAsync(
        CambiarRolDto request)
    {
        var usuario = await _userManager.FindByIdAsync(
            request.UsuarioId);

        if (usuario is null)
        {
            return ApiResponse<string>.Fail(
                "Usuario no encontrado.",
                404);
        }

        var tieneRol = await _userManager.IsInRoleAsync(
            usuario,
            request.Rol);

        if (!tieneRol)
        {
            return ApiResponse<string>.Fail(
                "El usuario no posee ese rol.",
                400);
        }

        var resultado = await _userManager.RemoveFromRoleAsync(
            usuario,
            request.Rol);

        if (!resultado.Succeeded)
        {
            var errores = resultado.Errors
                .Select(x => x.Description)
                .ToList();

            return ApiResponse<string>.Fail(
                "No fue posible quitar el rol.",
                400,
                errores);
        }

        return ApiResponse<string>.Ok(
            request.Rol,
            "Rol eliminado correctamente.");
    }
}