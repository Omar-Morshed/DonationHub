namespace DonationHub.API.Extensions;

using DonationHub.Domain.Abstractions;
using Microsoft.AspNetCore.Mvc;


public static class ResultExtensions
{
    // 1️⃣ الدالة الأساسية: بتحول أي Result فاشل لـ HTTP ProblemDetails بالـ Status Code المناسب
    public static IActionResult ToProblemDetails(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("Cannot convert a successful result to ProblemDetails.");

        var (statusCode, title) = MapErrorType(result.Error.Type);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = result.Error.Description,
            Extensions =
            {
                // بنبعت كود الخطأ الصريح (زي Category.HasCampaigns) عشان الفرونت إند يقدر يميزه
                ["errorCode"] = result.Error.Code
            }
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }

    // 2️⃣ دوال اختيارية (Match) بتخلي الـ Controller يتكتب في سطر واحد بس
    public static IActionResult Match(
        this Result result,
        Func<IActionResult> onSuccess)
    {
        return result.IsSuccess
            ? onSuccess()
            : result.ToProblemDetails();
    }

    public static IActionResult Match<TValue>(
        this Result<TValue> result,
        Func<TValue, IActionResult> onSuccess)
    {
        return result.IsSuccess
            ? onSuccess(result.Data)
            : result.ToProblemDetails();
    }

    // 3️⃣ خريطة التحويل من لغة الـ Domain للغة الـ HTTP
    private static (int StatusCode, string Title) MapErrorType(ErrorType errorType) =>
    errorType switch
    {
        ErrorType.Validation   => (StatusCodes.Status400BadRequest, "Bad Request"),
        ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
        ErrorType.Forbidden    => (StatusCodes.Status403Forbidden, "Forbidden"),
        ErrorType.NotFound     => (StatusCodes.Status404NotFound, "Not Found"),
        ErrorType.Conflict     => (StatusCodes.Status409Conflict, "Conflict"),
        _                      => (StatusCodes.Status500InternalServerError, "Internal Server Error")
    };
}
