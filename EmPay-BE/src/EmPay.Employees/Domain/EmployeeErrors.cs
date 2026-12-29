using EmPay.BuildingBlocks.Results;

namespace EmPay.Employees.Domain;

public static class EmployeeErrors
{
    public static Error NotFound() => Error.NotFound("Employee was not found.");

    public static Error DuplicateEmail() =>
        Error.Conflict("email_taken", "This email is already used by another employee.", "email");
}
