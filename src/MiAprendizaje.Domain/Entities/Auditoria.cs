namespace MiAprendizaje.Domain.Entities;

public class Auditoria
{
    public long Id { get; set; }

    public string? UsuarioId { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    public string Accion { get; set; } = string.Empty;

    public string Entidad { get; set; } = string.Empty;

    public string? EntidadId { get; set; }

    public string? DatosAnteriores { get; set; }

    public string? DatosNuevos { get; set; }

    public string? DireccionIp { get; set; }

    public string? MetodoHttp { get; set; }

    public string? Ruta { get; set; }

    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;
}