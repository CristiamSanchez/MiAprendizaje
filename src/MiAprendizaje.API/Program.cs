using MiAprendizaje.Infrastructure.DependencyInjection;
using MiAprendizaje.Application.Mappings;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Application.Services;
using FluentValidation;
using MiAprendizaje.Application.DTOs.Clientes;
using MiAprendizaje.Application.DTOs.Productos;
using MiAprendizaje.Application.Validators.Clientes;
using MiAprendizaje.Application.Validators.Productos;
using MiAprendizaje.API.Middlewares;
using MiAprendizaje.Application.Features.Clientes.Commands.CreateCliente;
using Serilog;
using MiAprendizaje.Application.Behaviors;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MiAprendizaje.Infrastructure.Identity;
using MiAprendizaje.API.Services;
using Microsoft.EntityFrameworkCore;
using MiAprendizaje.Infrastructure.Persistence.Context;



Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

// Configuración de servicios de la aplicación
builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);
// Configuración de AutoMapper y MediatR
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateClienteCommandHandler>();

    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Configuración de servicios de aplicación
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddValidatorsFromAssemblyContaining<ClienteCreateDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ProductoCreateDtoValidator>();

// Configuración de Swagger
builder.Services.AddEndpointsApiExplorer();
// Configuración de Swagger con soporte para JWT
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        "bearer",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description =
                "Ingrese únicamente el token JWT, sin escribir la palabra Bearer."
        });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "bearer",
                document)] = []
        });
});

// Configuración de JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "No se encontró la configuración Jwt:Key.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "No se encontró la configuración Jwt:Issuer.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "No se encontró la configuración Jwt:Audience.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
    });

// Configuración de políticas de autorización
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("UsuarioAutenticado", policy =>
    {
        policy.RequireAuthenticatedUser();
    });

    options.AddPolicy("GestionarClientes", policy =>
    {
        policy.RequireRole("Administrador", "Operador");
    });

    options.AddPolicy("SoloAdministradores", policy =>
    {
        policy.RequireRole("Administrador");
    });
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();
    
// Configuración de CORS
var app = builder.Build();

Log.Information("===== API iniciada correctamente =====");

// Aplicar migraciones pendientes al iniciar la aplicación.
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<Program>>();

    try
    {
        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        logger.LogInformation(
            "Migraciones aplicadas correctamente.");
    }
    catch (Exception ex)
    {
        logger.LogError(
            ex,
            "Error aplicando las migraciones.");

        throw;
    }
}

var adminEmail =
    builder.Configuration["IdentitySeed:AdminEmail"];

var adminPassword =
    builder.Configuration["IdentitySeed:AdminPassword"];

if (!string.IsNullOrWhiteSpace(adminEmail) &&
    !string.IsNullOrWhiteSpace(adminPassword))
{
    await IdentitySeeder.InicializarAsync(
        app.Services,
        adminEmail,
        adminPassword);
}


// Configuración del middleware de manejo de excepciones
app.UseMiddleware<ExceptionMiddleware>();
// Configuración del middleware de autenticación y autorización
app.UseSwagger();
app.UseSwaggerUI();
// Configuración del middleware de registro de solicitudes
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
// Configuración del middleware de autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();
    
app.MapControllers();

app.Run();

public partial class Program
{
}
