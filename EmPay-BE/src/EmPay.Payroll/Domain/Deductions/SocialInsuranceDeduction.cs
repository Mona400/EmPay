namespace EmPay.Payroll.Domain.Deductions;

/// <summary>A percentage of base salary (not allowances), limited by an optional monthly cap.</summary>
public sealed class SocialInsuranceDeduction(PayrollSettings settings) : IPayrollDeduction
{
    public string Code => DeductionCodes.SocialInsurance;

    public string Name => "Social insurance";

    public decimal Calculate(PayrollEmployee employee, decimal grossPay)
    {
        var contribution = employee.BaseSalary * settings.SocialInsuranceRate;
        return settings.SocialInsuranceMonthlyCap is { } cap ? Math.Min(contribution, cap) : contribution;
    }
}
