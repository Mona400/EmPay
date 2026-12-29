namespace EmPay.BuildingBlocks.Results;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unprocessable,
    Unauthorized
}

public sealed record Error(
    ErrorType Type,
    string Code,
    string Message,
    IReadOnlyDictionary<string, string[]>? FieldErrors = null)
{
    public static Error Validation(string field, string message) =>
        new(ErrorType.Validation, "validation_failed", "One or more fields are invalid.",
            new Dictionary<string, string[]> { [field] = [message] });

    public static Error Validation(IReadOnlyDictionary<string, string[]> fieldErrors) =>
        new(ErrorType.Validation, "validation_failed", "One or more fields are invalid.", fieldErrors);

    public static Error NotFound(string message) =>
        new(ErrorType.NotFound, "not_found", message);

    public static Error Conflict(string code, string message, string? field = null) =>
        new(ErrorType.Conflict, code, message,
            field is null ? null : new Dictionary<string, string[]> { [field] = [message] });

    public static Error Unauthorized(string code, string message) =>
        new(ErrorType.Unauthorized, code, message);

    public static Error Unprocessable(string code, string message) =>
        new(ErrorType.Unprocessable, code, message);
}
