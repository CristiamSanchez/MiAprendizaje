using System.Net;
using System.Text.Json;
using MiAprendizaje.Shared.Responses;
using Serilog;
using MiAprendizaje.Application.Exceptions;

namespace MiAprendizaje.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
           await HandleExceptionAsync(context, ex);
        }
    }

   private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        ApiResponse<string> response;

        if (exception is ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            response = ApiResponse<string>.Fail(
                "Error de validación.",
                context.Response.StatusCode,
                validationException.Errors.ToList());
        }
        else
        {
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            response = ApiResponse<string>.Fail(
                "Ocurrió un error interno en el servidor.",
                context.Response.StatusCode);
        }

        var json = JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        await context.Response.WriteAsync(json);
    }
}