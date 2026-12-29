using System.Text.RegularExpressions;
using EmPay.BuildingBlocks.Results;

namespace EmPay.Employees.Domain;

public static class EmployeeValidator
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int TitleMaxLength = 100;
    public const int DepartmentMaxLength = 100;

    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static ValidationErrors Validate(EmployeeData data, DateOnly today)
    {
        var errors = new ValidationErrors();

        RequireText(errors, "fullName", data.FullName, NameMaxLength, "Full name");
        RequireText(errors, "jobTitle", data.JobTitle, TitleMaxLength, "Job title");
        RequireText(errors, "department", data.Department, DepartmentMaxLength, "Department");

        if (string.IsNullOrWhiteSpace(data.Email))
            errors.Add("email", "Email is required.");
        else if (data.Email.Length > EmailMaxLength || !EmailPattern.IsMatch(data.Email))
            errors.Add("email", "Email must be a valid address.");

        if (data.HireDate == default)
            errors.Add("hireDate", "Hire date is required.");
        else if (data.HireDate > today)
            errors.Add("hireDate", "Hire date cannot be in the future.");

        if (data.BaseSalary <= 0)
            errors.Add("baseSalary", "Base monthly salary must be greater than 0.");
        else if (HasMoreThanTwoDecimals(data.BaseSalary))
            errors.Add("baseSalary", "Base monthly salary can have at most 2 decimal places.");

        RequireOptionalAmount(errors, "monthlyAllowances", data.MonthlyAllowances, "Monthly allowances");
        RequireOptionalAmount(errors, "otherDeductions", data.OtherDeductions, "Other deductions");

        if (!Enum.IsDefined(data.Status))
            errors.Add("status", "Status must be Active or Inactive.");

        return errors;
    }

    private static void RequireText(ValidationErrors errors, string field, string? value, int maxLength, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
            errors.Add(field, $"{label} is required.");
        else if (value.Length > maxLength)
            errors.Add(field, $"{label} must be {maxLength} characters or fewer.");
    }

    private static void RequireOptionalAmount(ValidationErrors errors, string field, decimal amount, string label)
    {
        if (amount < 0)
            errors.Add(field, $"{label} cannot be negative.");
        else if (HasMoreThanTwoDecimals(amount))
            errors.Add(field, $"{label} can have at most 2 decimal places.");
    }

    private static bool HasMoreThanTwoDecimals(decimal amount) => decimal.Round(amount, 2) != amount;
}
