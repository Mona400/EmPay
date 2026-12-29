using EmPay.BuildingBlocks.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmPay.BuildingBlocks.Http;

public static class ProblemResponses
{
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : result.Error!.ToProblem();

    public static IResult ToProblem(this Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unprocessable => StatusCodes.Status422UnprocessableEntity,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        ProblemDetails problem = error.FieldErrors is null
            ? new ProblemDetails()
            : new HttpValidationProblemDetails(new Dictionary<string, string[]>(error.FieldErrors));

        problem.Status = status;
        problem.Title = TitleFor(error.Type);
        problem.Detail = error.Message;
        problem.Extensions["code"] = error.Code;

        return Microsoft.AspNetCore.Http.Results.Json(problem, statusCode: status, contentType: "application/problem+json");
    }

    private static string TitleFor(ErrorType type) => type switch
    {
        ErrorType.Validation => "Validation failed",
        ErrorType.NotFound => "Resource not found",
        ErrorType.Conflict => "Conflict",
        ErrorType.Unprocessable => "Request cannot be processed",
        ErrorType.Unauthorized => "Sign-in failed",
        _ => "Unexpected error"
    };
}
