using Application.Common.Errors;
using FluentValidation;
using NanoMediator;

namespace Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count == 0)
            return await next();

        var fieldErrors = failures
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray());

        var error = Error.Validation(
            "Validation.Failed",
            "One or more validation errors occurred.",
            fieldErrors);

        // Create the failure result. Since TResponse : Result, we know it's either
        // Result or Result<T>. We need to use reflection to call the correct Failure method.
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(error);
        }

        // For Result<T>, get the generic type argument and call Result<T>.Failure
        var resultType = typeof(TResponse);
        var failureMethod = resultType.GetMethod(
            nameof(Result.Failure),
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
            [typeof(Error)]);

        return (TResponse)failureMethod!.Invoke(null, [error])!;
    }
}
