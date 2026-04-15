using FluentValidation.Results;

namespace Application.Common.Errors;

public static class ResultFactory
{
    public static Result<T> ValidationError<T>(ValidationResult validationResult)
    {
        var fieldErrors = validationResult.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray());

        var error = Error.Validation(
            "Validation.Failed",
            "One or more validation errors occurred.",
            fieldErrors);

        return Result<T>.Failure(error);
    }

    public static Result<T> NotFound<T>(string entityName, object id)
    {
        var error = Error.NotFound(
            $"{entityName}.NotFound",
            $"{entityName} with identifier '{id}' was not found.");

        return Result<T>.Failure(error);
    }

    public static Result<T> Conflict<T>(string entityName, string reason)
    {
        var error = Error.Conflict(
            $"{entityName}.Conflict",
            reason);

        return Result<T>.Failure(error);
    }
}
