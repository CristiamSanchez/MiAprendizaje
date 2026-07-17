using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiAprendizaje.Application.DTOs.Auditorias;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Domain.Entities;
using MiAprendizaje.Infrastructure.Persistence.Context;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Infrastructure.Services;

public class AuditoriaService : IAuditoriaService
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AuditoriaService(
        ApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public Task RegistrarAsync(
        string accion,
        string entidad,
        string? entidadId = null,
        object? datosAnteriores = null,
        object? datosNuevos = null,
        CancellationToken cancellationToken = default)
    {
        var auditoria = new Auditoria
        {
            UsuarioId = _currentUserService.UsuarioId,
            NombreUsuario = _currentUserService.NombreUsuario,
            Accion = accion,
            Entidad = entidad,
            EntidadId = entidadId,

            DatosAnteriores = datosAnteriores is null
                ? null
                : JsonSerializer.Serialize(
                    datosAnteriores,
                    JsonOptions),

            DatosNuevos = datosNuevos is null
                ? null
                : JsonSerializer.Serialize(
                    datosNuevos,
                    JsonOptions),

            DireccionIp = _currentUserService.DireccionIp,
            MetodoHttp = _currentUserService.MetodoHttp,
            Ruta = _currentUserService.Ruta,
            FechaUtc = DateTime.UtcNow
        };
        _context.Auditorias.Add(auditoria);

        return Task.CompletedTask;
    }

    public async Task<ApiResponse<List<AuditoriaResponseDto>>> ObtenerTodasAsync(
        CancellationToken cancellationToken = default)
    {
        var auditorias = await _context.Auditorias
            .AsNoTracking()
            .OrderByDescending(x => x.FechaUtc)
            .Select(x => new AuditoriaResponseDto
            {
                Id = x.Id,
                UsuarioId = x.UsuarioId,
                NombreUsuario = x.NombreUsuario,
                Accion = x.Accion,
                Entidad = x.Entidad,
                EntidadId = x.EntidadId,
                DatosAnteriores = x.DatosAnteriores,
                DatosNuevos = x.DatosNuevos,
                DireccionIp = x.DireccionIp,
                MetodoHttp = x.MetodoHttp,
                Ruta = x.Ruta,
                FechaUtc = x.FechaUtc
            })
            .ToListAsync(cancellationToken);

        return ApiResponse<List<AuditoriaResponseDto>>.Ok(
            auditorias,
            "Auditorías obtenidas correctamente.");
    }
}