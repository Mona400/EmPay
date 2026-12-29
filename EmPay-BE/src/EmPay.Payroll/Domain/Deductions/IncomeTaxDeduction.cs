namespace EmPay.Payroll.Domain.Deductions;

/// <summary>Progressive tax: each bracket taxes only the part of gross pay that falls inside it.</summary>
public sealed class IncomeTaxDeduction(PayrollSettings settings) : IPayrollDeduction
{
    public string Code => DeductionCodes.IncomeTax;

    public string Name => "Income tax";

    public decimal Calculate(PayrollEmployee employee, decimal grossPay)
    {
        var tax = 0m;
        foreach (var bracket in settings.TaxBrackets)
        {
            if (grossPay <= bracket.Lower)
                break;

            var upper = bracket.Upper is { } limit ? Math.Min(grossPay, limit) : grossPay;
            tax += (upper - bracket.Lower) * bracket.Rate;
        }

        return tax;
    }
}
