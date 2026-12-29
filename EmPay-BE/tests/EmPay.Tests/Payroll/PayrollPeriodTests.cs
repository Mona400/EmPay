using EmPay.Payroll.Domain;
using Xunit;

namespace EmPay.Tests.Payroll;

public class PayrollPeriodTests
{
    [Fact]
    public void ValidMonth_Parses()
    {
        var parsed = PayrollPeriod.TryParse("2026-03", out var period);

        Assert.True(parsed);
        Assert.Equal(new PayrollPeriod(2026, 3), period);
    }

    [Theory]
    [InlineData("2026-3")]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    [InlineData("03-2026")]
    [InlineData("")]
    public void MalformedMonth_IsRejected(string text)
    {
        Assert.False(PayrollPeriod.TryParse(text, out _));
    }

    [Fact]
    public void NullMonth_IsRejected()
    {
        Assert.False(PayrollPeriod.TryParse(null, out _));
    }
}
