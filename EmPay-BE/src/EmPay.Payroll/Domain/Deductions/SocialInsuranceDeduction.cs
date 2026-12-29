namespace EmPay.Payroll.Domain.Deductions;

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
