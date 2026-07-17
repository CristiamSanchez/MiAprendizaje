using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MiAprendizaje.Application.DTOs.Auth;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Shared.Responses;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using MiAprendizaje.Infrastructure.Persistence.Context;


namespace MiAprendizaje.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private const string RolPredeterminado = "Usuario";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    private readonly ApplicationDbContext _context;

   public AuthService(
    UserManager<ApplicationUser> userManager,  RoleManager<IdentityRole> roleManager, IConfiguration configuration, ApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _context = context;
    }
    public async Task<ApiResponse<AuthResponseDto>> RegistrarAsync(
    RegisterDto request,
    string? ipAddress)
    {
        var usuarioExistente =
            await _userManager.FindByEmailAsync(request.Email);

        if (usuarioExistente is not null)
        {
            return ApiResponse<AuthResponseDto>.Fail(
                "El correo ya está registrado.",
                400);
        }

        var usuario = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            NombreCompleto = request.NombreCompleto.Trim(),
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        var resultado = await _userManager.CreateAsync(
            usuario,
            request.Password);

        if (!resultado.Succeeded)
        {
            var errores = resultado.Errors
                .Select(error => error.Description)
                .ToList();

            return ApiResponse<AuthResponseDto>.Fail(
                "No se pudo registrar el usuario.",
                400,
                errores);
        }

        if (!await _roleManager.RoleExistsAsync(RolPredeterminado))
        {
            await _roleManager.CreateAsync(
                new IdentityRole(RolPredeterminado));
        }

        await _userManager.AddToRoleAsync(
            usuario,
            RolPredeterminado);

        var token = await GenerarTokenAsync(usuario);

        return ApiResponse<AuthResponseDto>.Created(
            token,
            "Usuario registrado correctamente.");
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(
    LoginDto request,    string? ipAddress)
    {
        var usuario =
            await _userManager.FindByEmailAsync(request.Email);

        if (usuario is null || !usuario.Activo)
        {
            return ApiResponse<AuthResponseDto>.Fail(
                "Credenciales incorrectas.",
                401);
        }

        var passwordValido =
            await _userManager.CheckPasswordAsync(
                usuario,
                request.Password);

        if (!passwordValido)
        {
            return ApiResponse<AuthResponseDto>.Fail(
                "Credenciales incorrectas.",
                401);
        }

        var token = await GenerarParTokensAsync(  usuario,    ipAddress);

        return ApiResponse<AuthResponseDto>.Ok(
            token,
            "Inicio de sesión correcto.");
    }

    private async Task<AuthResponseDto> GenerarTokenAsync(
        ApplicationUser usuario)
    {
        var roles =
            await _userManager.GetRolesAsync(usuario);

        var minutosExpiracion =
            _configuration.GetValue<int>("Jwt:ExpirationMinutes");

        var fechaExpiracion =
            DateTime.UtcNow.AddMinutes(minutosExpiracion);

        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                usuario.Id),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new(
                ClaimTypes.NameIdentifier,
                usuario.Id),

            new(
                ClaimTypes.Name,
                usuario.NombreCompleto),

            new(
                ClaimTypes.Email,
                usuario.Email ?? string.Empty)
        };

        claims.AddRange(
            roles.Select(
                rol => new Claim(ClaimTypes.Role, rol)));

        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "No se configuró Jwt:Key.");

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: fechaExpiracion,
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler()
                .WriteToken(token),

            Expiration = fechaExpiracion,
            UsuarioId = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Email = usuario.Email ?? string.Empty,
            Roles = roles.ToList()
        };
    }

    public async Task<ApiResponse<AuthResponseDto>> RenovarTokenAsync(    RefreshTokenDto request,    string? ipAddress)
    {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return ApiResponse<AuthResponseDto>.Fail(
                    "El refresh token es obligatorio.",
                    400);
            }

            var tokenHash = CrearHash(request.RefreshToken);

            var tokenActual = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x =>
                    x.TokenHash == tokenHash);

            if (tokenActual is null ||
                !tokenActual.EstaActivo ||
                !tokenActual.User.Activo)
            {
                return ApiResponse<AuthResponseDto>.Fail(
                    "El refresh token no es válido o expiró.",
                    401);
            }

            // Rotación: el token utilizado queda revocado.
            tokenActual.FechaRevocacionUtc = DateTime.UtcNow;
            tokenActual.RevocadoDesdeIp = ipAddress;

            var nuevoRefreshToken = CrearRefreshToken(
                tokenActual.UserId,
                ipAddress);

            tokenActual.ReemplazadoPorTokenId =
                nuevoRefreshToken.Entidad.Id;

            _context.RefreshTokens.Add(
                nuevoRefreshToken.Entidad);

            await _context.SaveChangesAsync();

            var response = await GenerarAccessTokenAsync(
                tokenActual.User,
                nuevoRefreshToken.TokenPlano,
                nuevoRefreshToken.Entidad.FechaExpiracionUtc);

            return ApiResponse<AuthResponseDto>.Ok(
                response,
                "Token renovado correctamente.");
    }

    public async Task<ApiResponse<string>> RevocarTokenAsync(        RevokeTokenDto request,    string? ipAddress)
    {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return ApiResponse<string>.Fail(
                    "El refresh token es obligatorio.",
                    400);
            }

            var tokenHash = CrearHash(request.RefreshToken);

            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(x =>
                    x.TokenHash == tokenHash);

            if (refreshToken is null || !refreshToken.EstaActivo)
            {
                return ApiResponse<string>.Fail(
                    "El refresh token no es válido o ya fue revocado.",
                    400);
            }

            refreshToken.FechaRevocacionUtc = DateTime.UtcNow;
            refreshToken.RevocadoDesdeIp = ipAddress;

            await _context.SaveChangesAsync();

            return ApiResponse<string>.Ok(
                "Token revocado",
                "Sesión cerrada correctamente.");
    }
    
    private async Task<AuthResponseDto> GenerarParTokensAsync(    ApplicationUser usuario,    string? ipAddress)
    {
        var refreshToken = CrearRefreshToken(
            usuario.Id,
            ipAddress);

        _context.RefreshTokens.Add(refreshToken.Entidad);

        await _context.SaveChangesAsync();

        return await GenerarAccessTokenAsync(
            usuario,
            refreshToken.TokenPlano,
            refreshToken.Entidad.FechaExpiracionUtc);
    }

    private async Task<AuthResponseDto> GenerarAccessTokenAsync(    ApplicationUser usuario,    string refreshToken,
    DateTime refreshTokenExpiration)
    {
        var roles = await _userManager.GetRolesAsync(usuario);

        var expirationMinutes =
            _configuration.GetValue<int>(
                "Jwt:ExpirationMinutes");

        var expiration =
            DateTime.UtcNow.AddMinutes(expirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, usuario.Id),
            new(ClaimTypes.Name, usuario.NombreCompleto),
            new(ClaimTypes.Email, usuario.Email ?? string.Empty)
        };

        claims.AddRange(
            roles.Select(rol =>
                new Claim(ClaimTypes.Role, rol)));

        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "No se configuró Jwt:Key.");

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler()
                .WriteToken(jwt),

            Expiration = expiration,

            RefreshToken = refreshToken,

            RefreshTokenExpiration =
                refreshTokenExpiration,

            UsuarioId = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Email = usuario.Email ?? string.Empty,
            Roles = roles.ToList()
        };
    }

    private (    string TokenPlano,  RefreshToken Entidad ) CrearRefreshToken(  string userId,        string? ipAddress)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);

        var tokenPlano = Convert.ToBase64String(bytes);

        var expirationDays =
            _configuration.GetValue<int>(
                "Jwt:RefreshTokenExpirationDays");

        var entidad = new RefreshToken
        {
            Id = Guid.NewGuid(),
            TokenHash = CrearHash(tokenPlano),
            UserId = userId,
            FechaCreacionUtc = DateTime.UtcNow,
            FechaExpiracionUtc =
                DateTime.UtcNow.AddDays(expirationDays),
            CreadoDesdeIp = ipAddress
        };

        return (tokenPlano, entidad);
    }

    private static string CrearHash(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(bytes);
    }

}