using EmPay.Payroll.Domain;
using Xunit;

namespace EmPay.Tests.Payroll;

public class PayrollCalculatorTests
{
    private static readonly PayrollPeriod March2026 = new(2026, 3);

    private static Payslip Calculate(decimal baseSalary, decimal allowances = 0m)
    {
        var employee = new PayrollEmployee(Guid.Empty, "Test", true, new DateOnly(2020, 1, 1), baseSalary, allowances);
        return new PayrollCalculator(PayrollTestSettings.Create()).Calculate(employee, March2026);
    }

    [Fact]
    public void ZeroAllowances_BelowFirstBracket_PaysNoTax()
    {
        var slip = Calculate(4000m);

        Assert.Equal(4000m, slip.GrossPay);
        Assert.Equal(0m, slip.IncomeTax);
        Assert.Equal(440m, slip.SocialInsurance);
        Assert.Equal(3560m, slip.NetPay);
    }

    [Fact]
    public void GrossExactlyOnFirstBoundary_PaysNoTax()
    {
        var slip = Calculate(5000m);

        Assert.Equal(0m, slip.IncomeTax);
    }

    [Fact]
    public void GrossExactlyOnSecondBoundary_TaxIsOnlyTheSecondBracket()
    {
        var slip = Calculate(15000m);

        Assert.Equal(1000m, slip.IncomeTax);
        Assert.Equal(1000m, slip.SocialInsurance);
        Assert.Equal(13000m, slip.NetPay);
    }

    [Fact]
    public void GrossJustAboveSecondBoundary_AddsTopBracketOnly()
    {
        var slip = Calculate(15000m, 1m);

        Assert.Equal(1000.20m, slip.IncomeTax);
    }

    [Fact]
    public void SocialInsurance_IsCappedAtMonthlyLimit()
    {
        var slip = Calculate(20000m);

        Assert.Equal(1000m, slip.SocialInsurance);
    }

    [Fact]
    public void SocialInsurance_BelowCap_IsPercentageOfBaseSalary()
    {
        var slip = Calculate(3000m);

        Assert.Equal(330m, slip.SocialInsurance);
    }

    [Fact]
    public void Allowances_AreIncludedInGrossButNotInSocialInsurance()
    {
        var slip = Calculate(12000m, 2000m);

        Assert.Equal(14000m, slip.GrossPay);
        Assert.Equal(900m, slip.IncomeTax);
        Assert.Equal(1000m, slip.SocialInsurance);
        Assert.Equal(12100m, slip.NetPay);
    }

    [Fact]
    public void Rounding_TaxHalfCentRoundsAwayFromZero()
    {
        var slip = Calculate(5000.05m);

        Assert.Equal(0.01m, slip.IncomeTax);
    }

    [Fact]
    public void Rounding_TinyTaxRoundsToZero()
    {
        var slip = Calculate(5000m, 0.01m);

        Assert.Equal(0m, slip.IncomeTax);
    }

    [Fact]
    public void Rounding_InsuranceIsRoundedToCents()
    {
        var slip = Calculate(3333.33m);

        Assert.Equal(366.67m, slip.SocialInsurance);
    }
}
