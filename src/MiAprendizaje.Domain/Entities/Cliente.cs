namespace MiAprendizaje.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Identidad { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}