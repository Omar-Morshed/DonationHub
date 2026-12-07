using System.Text.Json;
using DonationHub.Domain.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.API.Controllers;

public static class ErrorTypeExtension
{
    public static int ToStatusCode(this ErrorType type) =>
        type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.PayloadTooLarge => StatusCodes.Status413PayloadTooLarge,
            ErrorType.UnprocessableEntity => StatusCodes.Status422UnprocessableEntity,
            ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
            _ => StatusCodes.Status500InternalServerError
        };
}

[ApiController]
[Route("api/[controller]")]
public class ApiControllerBase : ControllerBase
{
    public IActionResult ProblemFrom(Error error)
    {
        var status = error.Type.ToStatusCode();
        var problemDetails = ProblemDetailsFactory.CreateProblemDetails(
            HttpContext,
            statusCode: status,
            title: error.Description,
            type: $"https://httpstatuses.io/{status}"
        );

        problemDetails.Extensions["code"] = error.Code;

        // لو الخطأ جاي من ValidationBehavior أو ValidationError، بنضيف قاموس أخطاء الحقول
        if (error is ValidationError validation)
        {
            problemDetails.Extensions["errors"] = validation.Errors.ToDictionary(
                e => JsonNamingPolicy.CamelCase.ConvertName(e.Key), // يحول TitleEn -> titleEn
                e => e.Value
            );
        }

        return new ObjectResult(problemDetails)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}
