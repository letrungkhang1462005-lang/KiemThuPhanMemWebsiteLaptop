using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LaptopStore.Api.Helpers;

/// <summary>
/// Ngoại lệ nghiệp vụ tùy chỉnh mang theo mã trạng thái HTTP để Middleware xử lý tập trung.
/// </summary>
public class AppException : Exception
{
    public int StatusCode { get; }
    public object? ErrorData { get; }

    public AppException(string message, int statusCode = 400, object? errorData = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorData = errorData;
    }
}

/// <summary>
/// Attribute kiểm tra chống chèn mã độc XSS (thẻ script, iframe, javascript:, event handler) ngay tại tầng API DTO.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public class NoHtmlScriptAttribute : ValidationAttribute
{
    private static readonly Regex DangerousPattern = new(
        @"<\s*/?\s*(script|iframe|object|embed|svg|img|body|link|meta)\b|javascript\s*:|\bon\w+\s*=",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public NoHtmlScriptAttribute()
    {
        ErrorMessage = "Trường {0} chứa nội dung HTML/JavaScript không an toàn (nghi vấn XSS).";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string str && !string.IsNullOrWhiteSpace(str))
        {
            if (DangerousPattern.IsMatch(str))
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
        }
        return ValidationResult.Success;
    }
}
