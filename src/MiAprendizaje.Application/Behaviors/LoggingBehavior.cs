using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MiAprendizaje.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(
        ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var nombrePeticion = typeof(TRequest).Name;
        var cronometro = Stopwatch.StartNew();

        _logger.LogInformation(
            "Iniciando petición MediatR {NombrePeticion}",
            nombrePeticion);

        try
        {
            var response = await next();

            cronometro.Stop();

            _logger.LogInformation(
                "Petición MediatR {NombrePeticion} finalizada en {Tiempo} ms",
                nombrePeticion,
                cronometro.ElapsedMilliseconds);

            return response;
        }
        catch (Exception exception)
        {
            cronometro.Stop();

            _logger.LogError(
                exception,
                "Error ejecutando petición MediatR {NombrePeticion} después de {Tiempo} ms",
                nombrePeticion,
                cronometro.ElapsedMilliseconds);

            throw;
        }
    }
}