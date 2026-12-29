using EmPay.Payroll.Domain.Deductions;

namespace EmPay.Payroll.Domain;

/// <summary>
/// Net pay = gross pay - every registered deduction.
/// Rounding rule: every amount on the payslip is rounded to 2 decimal places, half away from zero,
/// once, on its final value. Tax is summed unrounded across brackets, then rounded once.
/// </summary>
public sealed class PayrollCalculator(IEnumerable<IPayrollDeduction> deductions)
{
    private readonly IReadOnlyList<IPayrollDeduction> _deductions = deductions.ToList();

    public Payslip Calculate(PayrollEmployee employee, PayrollPeriod period)
    {
        var grossPay = Round(employee.BaseSalary + employee.MonthlyAllowances);

        var lines = _deductions
            .Select(deduction => new DeductionLine(
                deduction.Code, deduction.Name, Round(deduction.Calculate(employee, grossPay))))
            .ToList();

        var totalDeductions = lines.Sum(line => line.Amount);

        return new Payslip(
            employee.Id,
            employee.FullName,
            period.ToString(),
            employee.BaseSalary,
            employee.MonthlyAllowances,
            grossPay,
            lines,
            totalDeductions,
            grossPay - totalDeductions);
    }

    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
