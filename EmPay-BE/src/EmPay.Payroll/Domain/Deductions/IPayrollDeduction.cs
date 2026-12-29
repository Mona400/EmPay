namespace EmPay.Payroll.Domain.Deductions;

/// <summary>
/// One kind of deduction. To add a new kind, write a class that implements this interface
/// and register it in PayrollModule. The calculator does not change.
/// </summary>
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
