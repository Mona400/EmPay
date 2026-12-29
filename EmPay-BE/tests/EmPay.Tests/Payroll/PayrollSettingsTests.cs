using EmPay.Payroll.Domain;
using Xunit;

namespace EmPay.Tests.Payroll;

public class PayrollSettingsTests
{
    [Fact]
    public void Brackets_AreChainedFromZeroUpwards()
    {
        var settings = PayrollTestSettings.Create();

        Assert.Equal(0m, settings.TaxBrackets[0].Lower);
        Assert.Equal(5000m, settings.TaxBrackets[1].Lower);
        Assert.Equal(15000m, settings.TaxBrackets[2].Lower);
        Assert.Null(settings.TaxBrackets[2].Upper);
    }

    [Fact]
    public void NoBrackets_IsRejected()
    {
        Assert.Throws<InvalidOperationException>(() =>
            PayrollSettings.From(new PayrollOptions()));
    }

    [Fact]
    public void UpperLimitsThatDoNotIncrease_AreRejected()
    {
        var options = new PayrollOptions
        {
            TaxBrackets =
            [
                new TaxBracketOptions { Upper = 5000, Rate = 0.1m },
                new TaxBracketOptions { Upper = 5000, Rate = 0.2m },
                new TaxBracketOptions { Upper = null, Rate = 0.3m }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => PayrollSettings.From(options));
    }

    [Fact]
    public void UnboundedBracket_OnlyAllowedLast()
    {
        var options = new PayrollOptions
        {
            TaxBrackets =
            [
                new TaxBracketOptions { Upper = null, Rate = 0.1m },
                new TaxBracketOptions { Upper = null, Rate = 0.2m }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => PayrollSettings.From(options));
    }

    [Fact]
    public void RateOutsideZeroToOne_IsRejected()
    {
        var options = new PayrollOptions
        {
            TaxBrackets = [new TaxBracketOptions { Upper = null, Rate = 1.5m }]
        };

        Assert.Throws<InvalidOperationException>(() => PayrollSettings.From(options));
    }
}
