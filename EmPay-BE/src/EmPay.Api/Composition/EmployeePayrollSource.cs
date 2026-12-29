using EmPay.Employees.Application;
using EmPay.Employees.Domain;
using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;

namespace EmPay.Api.Composition;

internal sealed class EmployeePayrollSource(IEmployeeRepository employees) : IEmployeePayrollSource
{
    public async Task<PayrollEmployee?> FindAsync(Guid id, CancellationToken ct)
    {
        var employee = await employees.FindAsync(id, ct);
        return employee is null ? null : ToPayrollEmployee(employee);
    }

    public async Task<IReadOnlyList<PayrollEmployee>> ListAsync(CancellationToken ct)
    {
        var all = await employees.ListAllAsync(ct);
        return all.Select(ToPayrollEmployee).ToList();
    }

    private static PayrollEmployee ToPayrollEmployee(Employee employee) => new(
        employee.Id,
        employee.FullName,
        employee.Department,
        employee.Status == EmployeeStatus.Active,
        employee.HireDate,
        employee.BaseSalary,
        employee.MonthlyAllowances,
        employee.OtherDeductions);
}
