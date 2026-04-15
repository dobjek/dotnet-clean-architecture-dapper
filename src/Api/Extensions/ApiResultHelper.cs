using Application.Common.Errors;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Extensions;

public static class ApiResultHelper
{
    /// <summary>
    /// Converts a <see cref="Result{T}"/> to an appropriate HTTP result.
    /// Success returns 200 OK with the value. Failure maps ErrorType to HTTP status codes.
    /// </summary>
    public static IResult ToApiResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        return result.Error.Type switch
        {
            ErrorType.Validation => Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: result.Error.Code,
                detail: result.Error.Description,
                extensions: BuildErrorExtensions(result.Error)),

            ErrorType.NotFound => Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: result.Error.Code,
                detail: result.Error.Description),

            ErrorType.Conflict => Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: result.Error.Code,
                detail: result.Error.Description),

            ErrorType.Unauthorized => Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: result.Error.Code,
                detail: result.Error.Description),

            ErrorType.Forbidden => Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: result.Error.Code,
                detail: result.Error.Description),

            _ => Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: result.Error.Code,
                detail: result.Error.Description)
        };
    }

    /// <summary>
    /// Converts a <see cref="Result{T}"/> to a 201 Created response on success.
    /// </summary>
    public static IResult ToCreatedResult<T>(this Result<T> result, string uri)
    {
        if (result.IsSuccess)
            return Results.Created(uri, result.Value);

        return result.ToApiResult();
    }

    private static Dictionary<string, object?>? BuildErrorExtensions(Error error)
    {
        var extensions = new Dictionary<string, object?>();

        if (error.FieldErrors.Count > 0)
            extensions["fieldErrors"] = error.FieldErrors;

        if (error.GeneralErrors.Count > 0)
            extensions["generalErrors"] = error.GeneralErrors;

        return extensions.Count > 0 ? extensions : null;
    }
}
