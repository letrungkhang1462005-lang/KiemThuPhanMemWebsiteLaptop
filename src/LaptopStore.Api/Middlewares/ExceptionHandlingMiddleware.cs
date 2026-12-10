using System.Text.Json;
using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.Helpers;

namespace LaptopStore.Api.Middlewares;

/// <summary>
/// Middleware xử lý ngoại lệ tập trung cho toàn bộ pipeline HTTP.
/// Đảm bảo mọi lỗi phát sinh đều trả về cấu trúc JSON thống nhất: { success, message, data }.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (AppException appEx)
        {
            _logger.LogWarning("Lỗi nghiệp vụ [{StatusCode}]: {Message}", appEx.StatusCode, appEx.Message);
            await WriteJsonResponseAsync(context, appEx.StatusCode, appEx.Message, appEx.ErrorData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi hệ thống chưa xác định tại {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteJsonResponseAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Đã xảy ra lỗi hệ thống nội bộ. Vui lòng thử lại sau.",
                null);
        }
    }

    public static async Task WriteJsonResponseAsync(HttpContext context, int statusCode, string message, object? data = null)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var payload = ApiResponse<object?>.Fail(message, data);
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        await context.Response.WriteAsync(json);
    }
}
