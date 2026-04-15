namespace Application.Common.Errors;

public sealed record Error
{
    public string Code { get; }
    public string Description { get; }
    public ErrorType Type { get; }
    public IReadOnlyList<string> GeneralErrors { get; }
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    private Error(
        string code,
        string description,
        ErrorType type,
        IReadOnlyList<string>? generalErrors = null,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null)
    {
        Code = code;
        Description = description;
        Type = type;
        GeneralErrors = generalErrors ?? [];
        FieldErrors = fieldErrors ?? new Dictionary<string, string[]>();
    }

    public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);

    public static Error Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);

    public static Error Validation(
        string code,
        string description,
        IReadOnlyDictionary<string, string[]> fieldErrors) =>
        new(code, description, ErrorType.Validation, fieldErrors: fieldErrors);

    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);

    public static Error Unauthorized(string code, string description) =>
        new(code, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string description) =>
        new(code, description, ErrorType.Forbidden);

    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
}
