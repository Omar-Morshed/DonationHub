using DonationHub.Domain.Abstractions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.IdentityModel.Tokens.Experimental;
using ValidationError = DonationHub.Domain.Abstractions.ValidationError;

namespace DonationHub.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResultFactory<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // لو الـ Query أو الـ Command ده ملوش Validator، عدّيه للـ Handler على طول
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
            return await next();

        var errors = failures
            .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
            .ToDictionary(d => d.Key, d => d.Distinct().ToArray());

        return TResponse.FromError(new ValidationError(errors));
    }
}