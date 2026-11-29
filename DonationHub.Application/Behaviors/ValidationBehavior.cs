using FluentValidation;
using MediatR;

namespace DonationHub.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // 1️⃣ لو الـ Query أو الـ Command ده ملوش Validator، عدّيه للـ Handler على طول
        if (validator is null)
            return await next();

        // 2️⃣ نفس كودك القديم بالحرف!
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        return await next();
    }
}