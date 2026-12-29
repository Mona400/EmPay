using EmPay.BuildingBlocks.Results;
using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using EmPay.Payroll.Domain.Deductions;
using EmPay.Tests.Fakes;
using Xunit;

namespace EmPay.Tests.Payroll;

public class GetPayslipHandlerTests
{
    private static readonly Guid ActiveId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
    private static readonly Guid OverDeductedId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");
    private static readonly Guid InactiveId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002");

    private static GetPayslipHandler CreateHandler(FakePayrollSource source)
    {
        source.Employees.Add(new PayrollEmployee(ActiveId, "Active", "Engineering", true, new DateOnly(2025, 6, 1), 8000m, 500m, 0m));
        source.Employees.Add(new PayrollEmployee(InactiveId, "Inactive", "Finance", false, new DateOnly(2020, 1, 1), 8000m, 0m, 0m));
        source.Employees.Add(new PayrollEmployee(OverDeductedId, "Over", "Sales", true, new DateOnly(2020, 1, 1), 3000m, 0m, 5000m));

        var time = new FixedTimeProvider(new DateTimeOffset(2026, 3, 15, 9, 0, 0, TimeSpan.Zero));
        return new GetPayslipHandler(source, PayrollTestSettings.CreateCalculator(), time);
    }

    [Fact]
    public async Task ValidRequest_ReturnsPayslip()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(ActiveId, "2026-03", CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("2026-03", result.Value.Period);
        Assert.Equal(8500m, result.Value.GrossPay);
        Assert.Equal(350m, result.Value.AmountOf(DeductionCodes.IncomeTax));
        Assert.Equal(880m, result.Value.AmountOf(DeductionCodes.SocialInsurance));
        Assert.Equal(7270m, result.Value.NetPay);
    }

    [Fact]
    public async Task CurrentMonth_IsAllowed()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(ActiveId, "2026-03", CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task FutureMonth_IsRejected()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(ActiveId, "2026-04", CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.True(result.Error.FieldErrors!.ContainsKey("month"));
    }

    [Fact]
    public async Task MonthBeforeHireMonth_IsRejected()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(ActiveId, "2025-05", CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task HireMonth_IsAllowed()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(ActiveId, "2025-06", CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task InactiveEmployee_IsConflict()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(InactiveId, "2026-03", CancellationToken.None);

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
    }

    [Fact]
    public async Task UnknownEmployee_IsNotFound()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(Guid.NewGuid(), "2026-03", CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task MissingMonth_IsRejected()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(ActiveId, null, CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task DeductionsHigherThanGross_AreRejected()
    {
        var handler = CreateHandler(new FakePayrollSource());

        var result = await handler.HandleAsync(OverDeductedId, "2026-03", CancellationToken.None);

        Assert.Equal(ErrorType.Unprocessable, result.Error!.Type);
    }
}
