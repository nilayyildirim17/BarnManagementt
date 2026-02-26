using System.Net;
using System.Text.Json;

namespace API.Middleware;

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
            _logger.LogError("Hata oluştu: {Message}", ex.Message);
            _logger.LogError("Inner Exception: {Inner}", ex.InnerException?.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = ex switch
        {
            // 401 - Yetkisiz erişim
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Bu işlem için yetkiniz yok."),

            // 404 - Bulunamadı
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                ex.Message),

            // 400 - Geçersiz istek (bizim fırlattığımız hatalar)
            ArgumentException => (
                HttpStatusCode.BadRequest,
                ex.Message),

            // Veritabanı hataları
            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                ex.InnerException?.Message ?? ex.Message),

            // Diğer tüm hatalar
            _ => (
                HttpStatusCode.BadRequest,
                ex.InnerException?.Message ?? ex.Message)
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            StatusCode = (int)statusCode,
            Message = message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}