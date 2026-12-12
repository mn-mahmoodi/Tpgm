using System.Net;
using System.Text.Json;
using Core.Exceptions;
using Core.Specifications;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;

namespace Infrastructure.Middleware;

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _env;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, IHostEnvironment env, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _env = env;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string? message = null;
        HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;
        ApiResultStatusCode apiStatusCode = ApiResultStatusCode.ServerError;

        try
        {
            await _next(context);

            // Handle 401/403 responses (set by authorization middleware)
            if ((context.Response.StatusCode == 401 || context.Response.StatusCode == 403) && !context.Response.HasStarted)
            {
                httpStatusCode = (HttpStatusCode)context.Response.StatusCode;
                apiStatusCode = ApiResultStatusCode.UnAuthorized;

                message = context.Response.StatusCode == 401
                    ? "شما برای دسترسی به این منبع مجاز نیستید. لطفاً وارد شوید."
                    : "شما اجازه دسترسی به این منبع را ندارید.";

                if (_env.IsDevelopment())
                    message = $"Status Code: {context.Response.StatusCode}. {message}";

                _logger.LogWarning(message);

                context.Response.Clear();
                await WriteToResponseAsync(context, httpStatusCode, apiStatusCode, message);
            }
        }
        catch (AppException exception)
        {
            _logger.LogError(exception, exception.Message);
            httpStatusCode = exception.HttpStatus;
            apiStatusCode = exception.ApiStatusCode;

            message = _env.IsDevelopment()
                ? JsonSerializer.Serialize(new
                {
                    exception.Message,
                    exception.StackTrace,
                    InnerException = exception.InnerException?.Message,
                    AdditionalData = exception.AdditionalData
                })
                : exception.Message;

            await WriteToResponseAsync(context, httpStatusCode, apiStatusCode, message);
        }
        catch (SecurityTokenExpiredException exception)
        {
            _logger.LogWarning(exception, "JWT token expired");
            await WriteUnauthorizedResponseAsync(context, exception, tokenExpired: true);
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(exception, "Unauthorized access attempt");
            await WriteUnauthorizedResponseAsync(context, exception);
        }
        catch (SqlException sqlException)
        {
            _logger.LogError(sqlException, "Database error occurred");
            httpStatusCode = HttpStatusCode.BadRequest;
            apiStatusCode = ApiResultStatusCode.BadRequest;

            message = ProcessSqlException(sqlException, _env.IsDevelopment());

            if (_env.IsDevelopment())
            {
                var devMessage = new Dictionary<string, object>
                {
                    ["UserMessage"] = message,
                    ["SqlError"] = sqlException.Message,
                    ["ErrorNumber"] = sqlException.Number,
                    ["LineNumber"] = sqlException.LineNumber
                };
                message = JsonSerializer.Serialize(devMessage);
            }

            await WriteToResponseAsync(context, httpStatusCode, apiStatusCode, message);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception");
            httpStatusCode = HttpStatusCode.InternalServerError;
            apiStatusCode = ApiResultStatusCode.ServerError;

            message = _env.IsDevelopment()
                ? JsonSerializer.Serialize(new
                {
                    exception.Message,
                    exception.StackTrace,
                    InnerException = exception.InnerException?.Message
                })
                : "یک خطای داخلی سرور رخ داده است. لطفاً دوباره تلاش کنید.";

            await WriteToResponseAsync(context, httpStatusCode, apiStatusCode, message);
        }
    }

    private static async Task WriteToResponseAsync(HttpContext context, HttpStatusCode httpStatusCode, ApiResultStatusCode apiStatusCode, string? message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        var result = new ApiResult(false, apiStatusCode, message);
        
        // Use JsonSerializerDefaults.Web for consistent serialization
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        context.Response.Clear();
        context.Response.StatusCode = (int)httpStatusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(json);
    }

    private async Task WriteUnauthorizedResponseAsync(HttpContext context, Exception exception, bool tokenExpired = false)
    {
        string? message = null;
        if (_env.IsDevelopment())
        {
            var details = new Dictionary<string, string>
            {
                ["Exception"] = exception.Message,
                ["StackTrace"] = exception.StackTrace ?? ""
            };
            if (tokenExpired && exception is SecurityTokenExpiredException expired)
                details["Expires"] = expired.Expires.ToString();

            message = JsonSerializer.Serialize(details);
        }
        else
        {
            message = tokenExpired 
                ? "توکن شما منقضی شده است. لطفاً دوباره وارد شوید."
                : "شما برای دسترسی به این منبع مجاز نیستید.";
        }

        await WriteToResponseAsync(context, HttpStatusCode.Unauthorized, ApiResultStatusCode.UnAuthorized, message);
    }

    private static string ProcessSqlException(SqlException ex, bool isDevelopment)
    {
        return ex.Number switch
        {
            547 => ExtractForeignKeyErrorMessage(ex.Message),
            2601 => "امکان درج کلید تکراری وجود ندارد. رکوردی با این مقدار منحصر به فرد از قبل موجود است.",
            2627 => "امکان درج کلید تکراری وجود ندارد. رکوردی با این کلید اصلی از قبل موجود است.",
            -2 => "عملیات پایگاه داده به دلیل وقفه زمانی متوقف شد. لطفاً دوباره تلاش کنید.",
            53 => "امکان اتصال به پایگاه داده وجود ندارد. لطفاً با پشتیبانی تماس بگیرید.",
            _ => isDevelopment ? $"خطای پایگاه داده: {ex.Message}" : "یک خطای پایگاه داده رخ داده است. لطفاً داده‌های خود را بررسی کرده و دوباره تلاش کنید."
        };
    }

    private static string ExtractForeignKeyErrorMessage(string sqlMessage)
    {
        try
        {
            var match = Regex.Match(sqlMessage, @"""FK_(\w+)_(\w+)_(\w+)""");
            if (match.Success)
            {
                var tableName = match.Groups[1].Value;
                var referencedTable = match.Groups[2].Value;
                var columnName = match.Groups[3].Value;
                return $"{columnName} نامعتبر است. {Singularize(referencedTable)} انتخاب شده وجود ندارد. لطفاً مقدار معتبری را انتخاب کنید.";
            }

            var tableMatch = Regex.Match(sqlMessage, @"table\s+""dbo\.(\w+)""");
            if (tableMatch.Success)
            {
                var tableName = tableMatch.Groups[1].Value;
                return $"ارجاع نامعتبر. {Singularize(tableName)} انتخاب شده وجود ندارد. لطفاً مقدار معتبری را انتخاب کنید.";
            }
        }
        catch
        {
            // Parsing failure - return generic message
        }

        return "ارجاع نامعتبر. آیتم انتخاب شده در پایگاه داده وجود ندارد. لطفاً گزینه معتبری را انتخاب کنید.";
    }

    private static string Singularize(string word)
    {
        if (word.EndsWith("ies", StringComparison.OrdinalIgnoreCase))
            return word[..^3] + "y";
        if (word.EndsWith("s", StringComparison.OrdinalIgnoreCase) && !word.EndsWith("ss", StringComparison.OrdinalIgnoreCase))
            return word[..^1];
        return word;
    }
}
