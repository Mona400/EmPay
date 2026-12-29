using EmPay.Payroll.Domain;
using EmPay.Payroll.Domain.Deductions;
using Xunit;

namespace EmPay.Tests.Payroll;

public class PayrollCalculatorTests
{
    private static readonly PayrollPeriod March2026 = new(2026, 3);

    private static Payslip Calculate(decimal baseSalary, decimal allowances = 0m, decimal otherDeductions = 0m)
    {
        var employee = new PayrollEmployee(
            Guid.Empty, "Test", "Engineering", true, new DateOnly(2020, 1, 1), baseSalary, allowances, otherDeductions);
        return PayrollTestSettings.CreateCalculator().Calculate(employee, March2026);
    }

    [Fact]
    public void ZeroAllowances_BelowFirstBracket_PaysNoTax()
    {
        var slip = Calculate(4000m);

        Assert.Equal(4000m, slip.GrossPay);
        Assert.Equal(0m, slip.AmountOf(DeductionCodes.IncomeTax));
        Assert.Equal(440m, slip.AmountOf(DeductionCodes.SocialInsurance));
        Assert.Equal(3560m, slip.NetPay);
    }

    [Fact]
    public void GrossExactlyOnFirstBoundary_PaysNoTax()
    {
        var slip = Calculate(5000m);

        Assert.Equal(0m, slip.AmountOf(DeductionCodes.IncomeTax));
    }

    [Fact]
    public void GrossExactlyOnSecondBoundary_TaxIsOnlyTheSecondBracket()
    {
        var slip = Calculate(15000m);

        Assert.Equal(1000m, slip.AmountOf(DeductionCodes.IncomeTax));
        Assert.Equal(1000m, slip.AmountOf(DeductionCodes.SocialInsurance));
        Assert.Equal(13000m, slip.NetPay);
    }

    [Fact]
    public void GrossJustAboveSecondBoundary_AddsTopBracketOnly()
    {
        var slip = Calculate(15000m, 1m);

        Assert.Equal(1000.20m, slip.AmountOf(DeductionCodes.IncomeTax));
    }

    [Fact]
    public void SocialInsurance_IsCappedAtMonthlyLimit()
    {
        var slip = Calculate(20000m);

        Assert.Equal(1000m, slip.AmountOf(DeductionCodes.SocialInsurance));
    }

    [Fact]
    public void SocialInsurance_BelowCap_IsPercentageOfBaseSalary()
    {
        var slip = Calculate(3000m);

        Assert.Equal(330m, slip.AmountOf(DeductionCodes.SocialInsurance));
    }

    [Fact]
    public void Allowances_AreIncludedInGrossButNotInSocialInsurance()
    {
        var slip = Calculate(12000m, 2000m);

        Assert.Equal(14000m, slip.GrossPay);
        Assert.Equal(900m, slip.AmountOf(DeductionCodes.IncomeTax));
        Assert.Equal(1000m, slip.AmountOf(DeductionCodes.SocialInsurance));
        Assert.Equal(12100m, slip.NetPay);
    }

    [Fact]
    public void Rounding_TaxHalfCentRoundsAwayFromZero()
    {
        var slip = Calculate(5000.05m);

        Assert.Equal(0.01m, slip.AmountOf(DeductionCodes.IncomeTax));
    }

    [Fact]
    public void Rounding_TinyTaxRoundsToZero()
    {
        var slip = Calculate(5000m, 0.01m);

        Assert.Equal(0m, slip.AmountOf(DeductionCodes.IncomeTax));
    }

    [Fact]
    public void Rounding_InsuranceIsRoundedToCents()
    {
        var slip = Calculate(3333.33m);

        Assert.Equal(366.67m, slip.AmountOf(DeductionCodes.SocialInsurance));
    }

    [Fact]
    public void OtherDeductions_ReduceNetButNotTaxOrInsurance()
    {
        var without = Calculate(8000m);
        var with = Calculate(8000m, otherDeductions: 250.50m);

        Assert.Equal(250.50m, with.AmountOf(DeductionCodes.Other));
        Assert.Equal(without.AmountOf(DeductionCodes.IncomeTax), with.AmountOf(DeductionCodes.IncomeTax));
        Assert.Equal(without.AmountOf(DeductionCodes.SocialInsurance), with.AmountOf(DeductionCodes.SocialInsurance));
        Assert.Equal(without.NetPay - 250.50m, with.NetPay);
    }

    [Fact]
    public void NetPay_IsGrossMinusTheSumOfAllLines()
    {
        var slip = Calculate(16789.37m, 1234.56m, 78.90m);

        Assert.Equal(slip.Deductions.Sum(line => line.Amount), slip.TotalDeductions);
        Assert.Equal(slip.GrossPay - slip.TotalDeductions, slip.NetPay);
    }

    [Fact]
    public void NewDeductionType_CanBeAddedWithoutChangingTheCalculator()
    {
        var calculator = new PayrollCalculator([new FlatFee()]);
        var employee = new PayrollEmployee(
            Guid.Empty, "Test", "Engineering", true, new DateOnly(2020, 1, 1), 1000m, 0m, 0m);

        var slip = calculator.Calculate(employee, March2026);

        Assert.Equal(990m, slip.NetPay);
    }

    private sealed class FlatFee : IPayrollDeduction
    {
        public string Code => "flat_fee";
        public string Name => "Flat fee";
        public decimal Calculate(PayrollEmployee employee, decimal grossPay) => 10m;
    }
}
