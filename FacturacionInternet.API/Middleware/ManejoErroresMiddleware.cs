using FacturacionInternet.Domain.Exceptions;

namespace FacturacionInternet.API.Middleware;

/// <summary>Convierte las excepciones de negocio en respuestas HTTP claras: { "mensaje": "..." }.</summary>
public class ManejoErroresMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ManejoErroresMiddleware> _logger;

    public ManejoErroresMiddleware(RequestDelegate next, ILogger<ManejoErroresMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DominioException ex)
        {
            await Responder(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (NoEncontradoException ex)
        {
            await Responder(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await Responder(context, StatusCodes.Status500InternalServerError, "Ocurrió un error interno en el servidor.");
        }
    }

    private static Task Responder(HttpContext context, int status, string mensaje)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { mensaje });
    }
}
