using System.Net;
using AppFacturacion.Application.Common.Exceptions;

namespace AppFacturacion.Api.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (RequestValidationException validationException)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            var response = new
            {
                type = "https://httpstatuses.com/400",
                title = "Validation error",
                status = context.Response.StatusCode,
                errors = validationException.Errors
            };

            await context.Response.WriteAsJsonAsync(response);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception captured by global middleware.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                type = "https://httpstatuses.com/500",
                title = "Internal server error",
                status = context.Response.StatusCode
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
