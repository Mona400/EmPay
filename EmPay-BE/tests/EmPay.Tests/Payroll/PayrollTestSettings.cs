using EmPay.Payroll.Domain;
using EmPay.Payroll.Domain.Deductions;

namespace EmPay.Tests.Payroll;

internal static class PayrollTestSettings
{
    public static PayrollSettings Create() => PayrollSettings.From(new PayrollOptions
    {
        TaxBrackets =
        [
            new TaxBracketOptions { Upper = 5000, Rate = 0m },
            new TaxBracketOptions { Upper = 15000, Rate = 0.10m },
            new TaxBracketOptions { Upper = null, Rate = 0.20m }
        ],
        SocialInsurance = new SocialInsuranceOptions { Rate = 0.11m, MonthlyCap = 1000m }
    });

    public static PayrollCalculator CreateCalculator()
    {
        var settings = Create();
        return new PayrollCalculator(
            [new IncomeTaxDeduction(settings), new SocialInsuranceDeduction(settings), new OtherDeduction()]);
    }
}
