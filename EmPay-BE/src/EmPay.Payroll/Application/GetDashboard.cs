using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Time;
using EmPay.Payroll.Domain;

namespace EmPay.Payroll.Application;

public sealed record DepartmentTotal(string Department, int Employees, decimal NetPay);

public sealed record YearCount(int Year, int Count);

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
    IReadOnlyList<DeductionLine> Deductions,
    IReadOnlyList<DepartmentTotal> Departments,
    IReadOnlyList<YearCount> HiresPerYear,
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
            .Select(employee => (Employee: employee, Payslip: calculator.Calculate(employee, period)))
            .ToList();
        var payable = calculated.Where(item => item.Payslip.NetPay >= 0).ToList();

        return new Dashboard(
            period.ToString(),
            all.Count,
            all.Count(employee => employee.IsActive),
            all.Count(employee => !employee.IsActive),
            calculated.Count - payable.Count,
            payable.Sum(item => item.Payslip.GrossPay),
            payable.Sum(item => item.Payslip.TotalDeductions),
            payable.Sum(item => item.Payslip.NetPay),
            payable
                .SelectMany(item => item.Payslip.Deductions)
                .GroupBy(line => (line.Code, line.Name))
                .Select(group => new DeductionLine(group.Key.Code, group.Key.Name, group.Sum(line => line.Amount)))
                .ToList(),
            payable
                .GroupBy(item => item.Employee.Department)
                .Select(group => new DepartmentTotal(group.Key, group.Count(), group.Sum(item => item.Payslip.NetPay)))
                .OrderByDescending(total => total.NetPay)
                .ToList(),
            all
                .GroupBy(employee => employee.HireDate.Year)
                .Select(group => new YearCount(group.Key, group.Count()))
                .OrderBy(item => item.Year)
                .ToList(),
            all
                .OrderByDescending(employee => employee.HireDate)
                .Take(RecentHireCount)
                .Select(employee => new RecentHire(employee.Id, employee.FullName, employee.Department, employee.HireDate))
                .ToList());
    }
}
