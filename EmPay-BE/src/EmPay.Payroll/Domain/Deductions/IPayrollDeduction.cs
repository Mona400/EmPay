namespace EmPay.Payroll.Domain.Deductions;

public interface IPayrollDeduction
{
    string Code { get; }

    string Name { get; }

    decimal Calculate(PayrollEmployee employee, decimal grossPay);
}

public static class DeductionCodes
{
    public const string IncomeTax = "income_tax";
    public const string SocialInsurance = "social_insurance";
    public const string Other = "other";
}
