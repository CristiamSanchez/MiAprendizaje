namespace MiAprendizaje.Application.DTOs.Auth;

public class RevokeTokenDto
{
    public string RefreshToken { get; set; } = string.Empty;
}