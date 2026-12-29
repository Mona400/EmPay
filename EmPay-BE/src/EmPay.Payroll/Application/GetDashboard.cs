using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Time;
using EmPay.Payroll.Domain;

namespace EmPay.Payroll.Application;

public sealed record RecentHire(Guid Id, string FullName, string Department, DateOnly HireDate);

/// <param name="PayslipsToReview">Employees whose deductions are higher than their gross pay. They are left out of the totals.</param>
public sealed record Dashboard(
    string Period,
    int TotalEmployees,
    int ActiveEmployees,
    int InactiveEmployees,
    int PayslipsToReview,
    decimal GrossPay,
    decimal TotalDeductions,
    decimal NetPay,
    IReadOnlyList<RecentHire> RecentHires);

public sealed class GetDashboardHandler(IEmployeePayrollSource employees, PayrollCalculator calculator, TimeProvider time)
{
    private const int RecentHireCount = 5;

    public async Task<Result<Dashboard>> HandleAsync(string? month, CancellationToken ct)
    {
        var current = PayrollPeriod.FromDate(time.Today());
        var period = current;

        if (month is not null && !PayrollPeriod.TryParse(month, out period))
            return Error.Validation("month", "Month must use the format yyyy-MM.");

        if (period.Index > current.Index)
            return Error.Validation("month", "Dashboard month cannot be in the future.");

        var all = await employees.ListAsync(ct);

        var calculated = all
            .Where(employee => employee.IsOnPayroll(period))
            .Select(employee => calculator.Calculate(employee, period))
            .ToList();
        var payable = calculated.Where(payslip => payslip.NetPay >= 0).ToList();

        return new Dashboard(
            period.ToString(),
            all.Count,
            all.Count(employee => employee.IsActive),
            all.Count(employee => !employee.IsActive),
            calculated.Count - payable.Count,
            payable.Sum(payslip => payslip.GrossPay),
            payable.Sum(payslip => payslip.TotalDeductions),
            payable.Sum(payslip => payslip.NetPay),
            all
                .OrderByDescending(employee => employee.HireDate)
                .Take(RecentHireCount)
                .Select(employee => new RecentHire(employee.Id, employee.FullName, employee.Department, employee.HireDate))
                .ToList());
    }
}
