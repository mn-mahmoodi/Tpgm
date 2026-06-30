using System.Text.Json.Serialization;
using Core.Helpers;

namespace Core.Specifications;

/// <summary>
/// Standard API response wrapper for operations without data
/// </summary>
public class ApiResult
{
    public bool IsSuccess { get; set; }
    public ApiResultStatusCode StatusCode { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }

    public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, string? message = null, string? traceId = null)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        Message = message ?? statusCode.ToDisplay();
        TraceId = traceId;
    }

    /// <summary>
    /// Creates a success response
    /// </summary>
    public static ApiResult Success(string? message = null, string? traceId = null)
        => new(true, ApiResultStatusCode.Success, message, traceId);

    /// <summary>
    /// Creates an error response
    /// </summary>
    public static ApiResult Error(ApiResultStatusCode statusCode, string? message = null, string? traceId = null)
        => new(false, statusCode, message, traceId);
}

/// <summary>
/// Standard API response wrapper for operations with data
/// </summary>
/// <typeparam name="TData">Type of data payload</typeparam>
public class ApiResult<TData> : ApiResult where TData : class
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TData? Data { get; set; }

    public ApiResult(bool isSuccess, ApiResultStatusCode statusCode, TData? data, string? message = null, string? traceId = null)
        : base(isSuccess, statusCode, message, traceId)
    {
        Data = data;
    }

    /// <summary>
    /// Creates a success response with data
    /// </summary>
    public static ApiResult<TData> Success(TData data, string? message = null, string? traceId = null)
        => new(true, ApiResultStatusCode.Success, data, message, traceId);

    /// <summary>
    /// Creates an error response
    /// </summary>
    public static ApiResult<TData> Error(ApiResultStatusCode statusCode, string? message = null, string? traceId = null)
        => new(false, statusCode, null, message, traceId);
}