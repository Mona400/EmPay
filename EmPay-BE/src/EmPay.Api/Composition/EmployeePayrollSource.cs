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
        if (employee is null)
            return null;

        return new PayrollEmployee(
            employee.Id,
            employee.FullName,
            employee.Status == EmployeeStatus.Active,
            employee.HireDate,
            employee.BaseSalary,
            employee.MonthlyAllowances);
    }
}
