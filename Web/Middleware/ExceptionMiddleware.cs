using System.Text.Json;
using Application.Common.Exceptions;

namespace Web.Middleware;

public class ExceptionMiddleware (
    RequestDelegate next,
    IHostEnvironment env
    )
{
    private readonly RequestDelegate _next = next;
    private readonly IHostEnvironment _env = env;
    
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
    
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var (statusCode, message, errorCode) = GetExceptionInfo(exception);
        context.Response.StatusCode = statusCode;
        
        var response = new
        {
            success = false,
            message = message,
            errorCode = errorCode,
            statusCode = statusCode,
            details = _env.IsDevelopment() ? exception.ToString() : null
        };
        
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private (int statusCode, string message, string errorCode) GetExceptionInfo(Exception exception)
    {
        return exception switch
        {
            AppException appEx => (appEx.StatusCode, appEx.Message, appEx.ErrorCode),
            
            _ => (500, 
                _env.IsDevelopment() ? exception.Message : "An internal server error occurred",
                "INTERNAL_ERROR")
        };
    }
}
