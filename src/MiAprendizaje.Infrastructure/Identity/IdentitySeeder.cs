using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace MiAprendizaje.Infrastructure.Identity;

public static class IdentitySeeder
{
    private static readonly string[] Roles =
    {
        "Administrador",
        "Operador",
        "Usuario"
    };

    public static async Task InicializarAsync(
        IServiceProvider serviceProvider,
        string adminEmail,
        string adminPassword)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager =
            scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Crear roles si todavía no existen.
        foreach (var nombreRol in Roles)
        {
            if (!await roleManager.RoleExistsAsync(nombreRol))
            {
                var resultadoRol = await roleManager.CreateAsync(
                    new IdentityRole(nombreRol));

                if (!resultadoRol.Succeeded)
                {
                    var errores = string.Join(
                        ", ",
                        resultadoRol.Errors.Select(x => x.Description));

                    throw new InvalidOperationException(
                        $"No se pudo crear el rol {nombreRol}: {errores}");
                }
            }
        }

        // Crear administrador si todavía no existe.
        var administrador =
            await userManager.FindByEmailAsync(adminEmail);

        if (administrador is null)
        {
            administrador = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                NombreCompleto = "Administrador del sistema",
                EmailConfirmed = true,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            var resultadoUsuario = await userManager.CreateAsync(
                administrador,
                adminPassword);

            if (!resultadoUsuario.Succeeded)
            {
                var errores = string.Join(
                    ", ",
                    resultadoUsuario.Errors.Select(x => x.Description));

                throw new InvalidOperationException(
                    $"No se pudo crear el administrador: {errores}");
            }
        }

        if (!await userManager.IsInRoleAsync(
                administrador,
                "Administrador"))
        {
            var resultadoAsignacion =
                await userManager.AddToRoleAsync(
                    administrador,
                    "Administrador");

            if (!resultadoAsignacion.Succeeded)
            {
                var errores = string.Join(
                    ", ",
                    resultadoAsignacion.Errors.Select(x => x.Description));

                throw new InvalidOperationException(
                    $"No se pudo asignar el rol Administrador: {errores}");
            }
        }
    }
}