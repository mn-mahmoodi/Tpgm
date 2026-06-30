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
                    ? "You are not authorized to access this resource. Please login."
                    : "You do not have permission to access this resource.";

                if (_env.IsDevelopment())
                    message = $"Status Code: {context.Response.StatusCode}. {message}";

                // Log as Warning, not Error (since this is expected for missing authentication)
                _logger.LogWarning(message);

                context.Response.Clear();
                await WriteToResponseAsync(context, httpStatusCode, apiStatusCode, message);
            }
        }
        catch (AppException exception)
        {
            _logger.LogError(exception, exception.Message);
            httpStatusCode = exception.HttpStatusCode;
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
                : "An internal server error occurred. Please try again later.";

            await WriteToResponseAsync(context, httpStatusCode, apiStatusCode, message);
        }
    }

    private static async Task WriteToResponseAsync(HttpContext context, HttpStatusCode httpStatusCode, ApiResultStatusCode apiStatusCode, string? message)
    {
        if (context.Response.HasStarted)
        {
            // Response already started - cannot write error response
            return;
        }

        var traceId = context.TraceIdentifier;
        var result = new ApiResult(false, apiStatusCode, message)
        {
            // Add TraceId for debugging (if ApiResult supports it)
        };

        // You may extend ApiResult to include TraceId, e.g.:
        // var response = new { IsSuccess = false, StatusCode = apiStatusCode, Message = message, TraceId = traceId };
        var json = JsonSerializer.Serialize(result);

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

        await WriteToResponseAsync(context, HttpStatusCode.Unauthorized, ApiResultStatusCode.UnAuthorized, message);
    }

    private static string ProcessSqlException(SqlException ex, bool isDevelopment)
    {
        return ex.Number switch
        {
            547 => ExtractForeignKeyErrorMessage(ex.Message),
            2601 => "Cannot insert duplicate key. A record with this unique value already exists.",
            2627 => "Cannot insert duplicate key. A record with this primary key already exists.",
            -2 => "The database operation timed out. Please try again later.",
            53 => "Cannot connect to the database. Please contact support.",
            _ => isDevelopment ? $"Database error: {ex.Message}" : "A database error occurred. Please check your data and try again."
        };
    }

    private static string ExtractForeignKeyErrorMessage(string sqlMessage)
    {
        try
        {
            // Example: ... FOREIGN KEY constraint "FK_CatalogItems_Categories_CategoryId"
            var match = Regex.Match(sqlMessage, @"""FK_(\w+)_(\w+)_(\w+)""");
            if (match.Success)
            {
                var tableName = match.Groups[1].Value;       // e.g., CatalogItems
                var referencedTable = match.Groups[2].Value; // e.g., Categories
                var columnName = match.Groups[3].Value;      // e.g., CategoryId
                return $"Invalid {columnName}. The selected {Singularize(referencedTable)} does not exist. Please select a valid value.";
            }

            // Fallback: extract table name from pattern "table \"dbo.TableName\""
            var tableMatch = Regex.Match(sqlMessage, @"table\s+""dbo\.(\w+)""");
            if (tableMatch.Success)
            {
                var tableName = tableMatch.Groups[1].Value;
                return $"Invalid reference. The selected {Singularize(tableName)} does not exist. Please select a valid value.";
            }
        }
        catch
        {
            // Parsing failure - return generic message
        }

        return "Invalid reference. The selected item does not exist in the database. Please select a valid option.";
    }

    private static string Singularize(string word)
    {
        // Very basic singularization (just for error messages)
        if (word.EndsWith("ies", StringComparison.OrdinalIgnoreCase))
            return word[..^3] + "y";
        if (word.EndsWith("s", StringComparison.OrdinalIgnoreCase) && !word.EndsWith("ss", StringComparison.OrdinalIgnoreCase))
            return word[..^1];
        return word;
    }
}