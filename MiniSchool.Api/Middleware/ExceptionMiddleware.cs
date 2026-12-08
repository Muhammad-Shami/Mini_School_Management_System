using System.Net;
using System.Text.Json;
using MiniSchool.Application.Common;

namespace MiniSchool.Api.Middleware;

// Poori app ka "safety net": kahin bhi exception aaye to yahan pakdi jati hai
// aur user ko saaf ApiResponse milta hai (try-catch har controller mein nahi likhna parta).
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
            var (statusCode, message) = ex switch
            {
                NotFoundException => (HttpStatusCode.NotFound, ex.Message),
                ConflictException => (HttpStatusCode.Conflict, ex.Message),
                BadRequestException => (HttpStatusCode.BadRequest, ex.Message),
                UnauthorizedException => (HttpStatusCode.Unauthorized, ex.Message),
                _ => (HttpStatusCode.InternalServerError, "Server par koi masla aa gaya")
            };

            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(ex, "Unhandled exception");

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var body = ApiResponse<object>.Fail(message);
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(body, options));
        }
    }
}
