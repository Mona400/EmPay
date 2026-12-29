using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Time;
using EmPay.Payroll.Domain;

namespace EmPay.Payroll.Application;

public sealed class GetPayslipHandler(
    IEmployeePayrollSource employees,
    PayrollCalculator calculator,
    TimeProvider time)
{
    public async Task<Result<Payslip>> HandleAsync(Guid employeeId, string? month, CancellationToken ct)
    {
        if (!PayrollPeriod.TryParse(month, out var period))
            return Error.Validation("month", "Month is required and must use the format yyyy-MM.");

        var employee = await employees.FindAsync(employeeId, ct);
        if (employee is null)
            return Error.NotFound("Employee was not found.");

        if (!employee.IsActive)
            return Error.Conflict("employee_inactive", "Payslips are only generated for active employees.");

        if (period.Index > PayrollPeriod.FromDate(time.Today()).Index)
            return Error.Validation("month", "Payslip month cannot be in the future.");

        if (period.Index < PayrollPeriod.FromDate(employee.HireDate).Index)
            return Error.Validation("month", "Payslip month cannot be before the employee's hire month.");

        var payslip = calculator.Calculate(employee, period);
        if (payslip.NetPay < 0)
            return Error.Unprocessable("negative_net_pay", "Deductions are higher than gross pay. Review the employee's other deductions.");

        return payslip;
    }
}
