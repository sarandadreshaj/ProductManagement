using FluentValidation;
using System.Net;
using System.Text.Json;

namespace API.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var message = "An error occurred while processing your request.";

        switch (exception)
        {
            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                message = exception.Message;
                break;

            case KeyNotFoundException:
                code = HttpStatusCode.NotFound;
                message = exception.Message;
                break;

            case InvalidOperationException:
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
                break;

            case ArgumentException:
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
                break;

            case FluentValidation.ValidationException validationException:
                code = HttpStatusCode.BadRequest;
                var errors = validationException.Errors.Select(e => new
                {
                    property = e.PropertyName,
                    error = e.ErrorMessage
                });
                var validationResponse = new { message = "Validation failed", errors };
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)code;
                return context.Response.WriteAsync(JsonSerializer.Serialize(validationResponse));

            default:
                message = exception.Message;
                break;
        }

        var response = new
        {
            message,
            statusCode = (int)code
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}

