using Core.Helpers;
using System.Text.Json.Serialization;

namespace Core.Specifications;

/// <summary>
/// داده‌های صفحه‌بندی شده برای پاسخ‌های لیستی
/// </summary>
public class ApiListResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }

    // فیلدهای وضعیت برای استفاده در خطاها (اختیاری)
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSuccess { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ApiResultStatusCode? StatusCode { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }

    public ApiListResult() { }

    public ApiListResult(List<T> items, int page, int pageSize, int totalCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }

    private ApiListResult(bool isSuccess, ApiResultStatusCode statusCode, string? message = null, string? traceId = null)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        Message = message ?? statusCode.ToDisplay();
        TraceId = traceId;
        Items = new List<T>();
        Page = 1;
        PageSize = 1;
        TotalCount = 0;
        TotalPages = 0;
    }

    /// <summary>
    /// ایجاد پاسخ موفق با لیست و اطلاعات صفحه‌بندی
    /// </summary>
    public static ApiListResult<T> Success(List<T> items, int page, int pageSize, int totalCount, string? message = null, string? traceId = null)
    {
        return new ApiListResult<T>(items, page, pageSize, totalCount)
        {
            IsSuccess = true,
            StatusCode = ApiResultStatusCode.Success,
            Message = message ?? ApiResultStatusCode.Success.ToDisplay(),
            TraceId = traceId
        };
    }

    /// <summary>
    /// ایجاد پاسخ خطا
    /// </summary>
    public static ApiListResult<T> Error(ApiResultStatusCode statusCode, string? message = null, string? traceId = null)
    {
        return new ApiListResult<T>(false, statusCode, message, traceId);
    }
}