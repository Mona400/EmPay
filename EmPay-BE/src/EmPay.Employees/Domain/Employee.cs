using EmPay.BuildingBlocks.Results;

namespace EmPay.Employees.Domain;

public sealed class Employee
{
    private Employee()
    {
    }

    public Guid Id { get; private init; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string JobTitle { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
    public DateOnly HireDate { get; private set; }
    public decimal BaseSalary { get; private set; }
    public decimal MonthlyAllowances { get; private set; }
    public decimal OtherDeductions { get; private set; }
    public EmployeeStatus Status { get; private set; }

    public static Result<Employee> Create(Guid id, EmployeeData data, DateOnly today)
    {
        var normalized = data.Normalized();
        var error = EmployeeValidator.Validate(normalized, today).ToError();
        if (error is not null)
            return error;

        var employee = new Employee { Id = id };
        employee.Apply(normalized);
        return employee;
    }

    public Result Update(EmployeeData data, DateOnly today)
    {
        var normalized = data.Normalized();
        var error = EmployeeValidator.Validate(normalized, today).ToError();
        if (error is not null)
            return error;

        Apply(normalized);
        return Result.Success();
    }

    private void Apply(EmployeeData data)
    {
        FullName = data.FullName!;
        Email = data.Email!;
        JobTitle = data.JobTitle!;
        Department = data.Department!;
        HireDate = data.HireDate;
        BaseSalary = data.BaseSalary;
        MonthlyAllowances = data.MonthlyAllowances;
        OtherDeductions = data.OtherDeductions;
        Status = data.Status;
    }
}
