namespace EmPay.Payroll.Domain.Deductions;

/// <summary>A fixed monthly amount stored on the employee, for example a loan instalment.</summary>
public sealed class OtherDeduction : IPayrollDeduction
{
    public string Code => DeductionCodes.Other;

    public string Name => "Other deductions";

    public decimal Calculate(PayrollEmployee employee, decimal grossPay) => employee.OtherDeductions;
}
