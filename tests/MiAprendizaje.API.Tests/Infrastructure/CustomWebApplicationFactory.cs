using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiAprendizaje.Infrastructure.Persistence.Context;

namespace MiAprendizaje.API.Tests.Infrastructure;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            var settings = new Dictionary<string, string?>
            {
                /*
                 * IMPORTANTE:
                 * Esta debe ser una base exclusiva para pruebas.
                 * Nunca uses APPSBANADESA aquí.
                 */
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=WIN-QTVPL92ME2B;" +
                    "Database=MIAPRENDIZAJE_TESTS;" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;",

                ["Jwt:Key"] =
                    "CLAVE_EXCLUSIVA_PARA_PRUEBAS_INTEGRACION_2026_123456789",

                ["Jwt:Issuer"] =
                    "MiAprendizaje.Tests",

                ["Jwt:Audience"] =
                    "MiAprendizaje.Tests.Client",

                ["Jwt:ExpirationMinutes"] =
                    "15",

                ["Jwt:RefreshTokenExpirationDays"] =
                    "7",

                // Evita ejecutar el seeder normal.
                ["IdentitySeed:AdminEmail"] = "",
                ["IdentitySeed:AdminPassword"] = ""
            };

            configuration.AddInMemoryCollection(settings);
        });
    }

    protected override IHost CreateHost(
        IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        /*
         * Aplica las migraciones de EF Core
         * en la base exclusiva de pruebas.
         */
        context.Database.Migrate();

        return host;
    }
}