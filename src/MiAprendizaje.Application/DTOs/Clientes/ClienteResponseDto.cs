namespace MiAprendizaje.Application.DTOs.Clientes;

public class ClienteResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Identidad { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
}