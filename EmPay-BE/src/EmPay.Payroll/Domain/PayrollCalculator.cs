namespace EmPay.Payroll.Domain;

/// <summary>
/// Rounding rule: every amount on the payslip is rounded to 2 decimal places, half away from zero,
/// once, on its final value. Tax is summed unrounded across brackets, then rounded once.
/// </summary>
public sealed class PayrollCalculator(PayrollSettings settings)
{
    public Payslip Calculate(PayrollEmployee employee, PayrollPeriod period)
    {
        var grossPay = Round(employee.BaseSalary + employee.MonthlyAllowances);
        var incomeTax = Round(ProgressiveTax(grossPay));
        var socialInsurance = Round(SocialInsurance(employee.BaseSalary));
        var netPay = grossPay - incomeTax - socialInsurance;

        return new Payslip(
            employee.Id,
            employee.FullName,
            period.ToString(),
            employee.BaseSalary,
            employee.MonthlyAllowances,
            grossPay,
            incomeTax,
            socialInsurance,
            netPay);
    }

    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private decimal ProgressiveTax(decimal taxableIncome)
    {
        var tax = 0m;
        foreach (var bracket in settings.TaxBrackets)
        {
            if (taxableIncome <= bracket.Lower)
                break;

            var upper = bracket.Upper is { } limit ? Math.Min(taxableIncome, limit) : taxableIncome;
            tax += (upper - bracket.Lower) * bracket.Rate;
        }

        return tax;
    }

    private decimal SocialInsurance(decimal baseSalary)
    {
        var contribution = baseSalary * settings.SocialInsuranceRate;
        return settings.SocialInsuranceMonthlyCap is { } cap ? Math.Min(contribution, cap) : contribution;
    }
}
