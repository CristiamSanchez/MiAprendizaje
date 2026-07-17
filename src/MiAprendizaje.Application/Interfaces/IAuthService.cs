using MiAprendizaje.Application.DTOs.Auth;
using MiAprendizaje.Shared.Responses;

namespace MiAprendizaje.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegistrarAsync(
        RegisterDto request,
        string? ipAddress);

    Task<ApiResponse<AuthResponseDto>> LoginAsync(
        LoginDto request,
        string? ipAddress);

    Task<ApiResponse<AuthResponseDto>> RenovarTokenAsync(
        RefreshTokenDto request,
        string? ipAddress);

    Task<ApiResponse<string>> RevocarTokenAsync(
        RevokeTokenDto request,
        string? ipAddress);
}