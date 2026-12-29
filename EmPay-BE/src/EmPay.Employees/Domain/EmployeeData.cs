namespace EmPay.Employees.Domain;

public sealed record EmployeeData(
    string? FullName,
    string? Email,
    string? JobTitle,
    string? Department,
    DateOnly HireDate,
    decimal BaseSalary,
    decimal MonthlyAllowances = 0,
    EmployeeStatus Status = EmployeeStatus.Active,
    decimal OtherDeductions = 0)
{
    public EmployeeData Normalized() => this with
    {
        FullName = FullName?.Trim(),
        Email = Email?.Trim().ToLowerInvariant(),
        JobTitle = JobTitle?.Trim(),
        Department = Department?.Trim()
    };
}
