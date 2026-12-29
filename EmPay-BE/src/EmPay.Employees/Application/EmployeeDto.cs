using EmPay.Employees.Domain;

namespace EmPay.Employees.Application;

public sealed record EmployeeDto(
    Guid Id,
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseSalary,
    decimal MonthlyAllowances,
    decimal OtherDeductions,
    EmployeeStatus Status);

public static class EmployeeMapping
{
    public static EmployeeDto ToDto(this Employee employee) => new(
        employee.Id,
        employee.FullName,
        employee.Email,
        employee.JobTitle,
        employee.Department,
        employee.HireDate,
        employee.BaseSalary,
        employee.MonthlyAllowances,
        employee.OtherDeductions,
        employee.Status);
}
