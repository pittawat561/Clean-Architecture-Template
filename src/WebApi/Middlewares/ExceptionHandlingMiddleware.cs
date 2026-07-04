using System.Net;
using System.Text.Json;
using CleanArchitectureTemplate.Application.Common.Exceptions;
using CleanArchitectureTemplate.Domain.Exceptions;

namespace CleanArchitectureTemplate.WebApi.Middlewares;

/// <summary>
/// จับ Exception ทั้งหมดของระบบ แปลงเป็น JSON response รูปแบบเดียวกัน
/// ไม่ต้องเขียน try/catch ซ้ำในทุก Controller
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errors) = exception switch
        {
            ValidationException validationEx => ((int)HttpStatusCode.BadRequest, (object)validationEx.Errors),
            NotFoundException notFoundEx => ((int)HttpStatusCode.NotFound, (object)new[] { notFoundEx.Message }),
            DomainException domainEx => ((int)HttpStatusCode.BadRequest, (object)new[] { domainEx.Message }),
            UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, (object)new[] { "Unauthorized" }),
            _ => ((int)HttpStatusCode.InternalServerError, (object)new[] { "An unexpected error occurred." })
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var result = JsonSerializer.Serialize(new
        {
            success = false,
            errors
        });

        return context.Response.WriteAsync(result);
    }
}
