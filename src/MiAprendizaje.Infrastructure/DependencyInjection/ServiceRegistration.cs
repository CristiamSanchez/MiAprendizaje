using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiAprendizaje.Application.Interfaces;
using MiAprendizaje.Infrastructure.Identity;
using MiAprendizaje.Infrastructure.Persistence.Context;
using MiAprendizaje.Infrastructure.Persistence.Repositories;
using MiAprendizaje.Infrastructure.Services;
using MiAprendizaje.Infrastructure.Persistence;

namespace MiAprendizaje.Infrastructure.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Primero se registra el DbContext.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // 2. Luego Identity usa ese DbContext como almacenamiento.
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        // 3. Repositorios.
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();

        // 4. Servicios de infraestructura.
        services.AddScoped<IAuditoriaService, AuditoriaService>();

        // 4. Servicio de autenticación.
        services.AddScoped<IAuthService, AuthService>();
        
        // 5. Servicio de usuario.
        services.AddScoped<IUsuarioService, UsuarioService>();

        // 6. Unidad de trabajo.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}