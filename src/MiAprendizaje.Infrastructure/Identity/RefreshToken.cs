namespace MiAprendizaje.Infrastructure.Identity;

public class RefreshToken
{
    public Guid Id { get; set; }

    // Nunca almacenaremos el token original, solamente su hash.
    public string TokenHash { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public DateTime FechaCreacionUtc { get; set; }

    public DateTime FechaExpiracionUtc { get; set; }

    public DateTime? FechaRevocacionUtc { get; set; }

    public string? CreadoDesdeIp { get; set; }

    public string? RevocadoDesdeIp { get; set; }

    public Guid? ReemplazadoPorTokenId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public bool EstaExpirado =>
        DateTime.UtcNow >= FechaExpiracionUtc;

    public bool EstaRevocado =>
        FechaRevocacionUtc.HasValue;

    public bool EstaActivo =>
        !EstaExpirado && !EstaRevocado;
}