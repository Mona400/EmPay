namespace EmPay.Payroll.Domain.Deductions;

public sealed class OtherDeduction : IPayrollDeduction
{
    public string Code => DeductionCodes.Other;

    public string Name => "Other deductions";

    public decimal Calculate(PayrollEmployee employee, decimal grossPay) => employee.OtherDeductions;
}
