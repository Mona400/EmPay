using EmPay.BuildingBlocks.Results;
using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using EmPay.Tests.Fakes;
using Xunit;

namespace EmPay.Tests.Payroll;

public class GetDashboardHandlerTests
{
    private static PayrollEmployee Person(
        string name, string department, decimal salary, bool active = true, int hireYear = 2024, decimal other = 0m) =>
        new(Guid.NewGuid(), name, department, active, new DateOnly(hireYear, 1, 1), salary, 0m, other);

    private static GetDashboardHandler CreateHandler(params PayrollEmployee[] people)
    {
        var source = new FakePayrollSource();
        source.Employees.AddRange(people);
        var time = new FixedTimeProvider(new DateTimeOffset(2026, 3, 15, 9, 0, 0, TimeSpan.Zero));
        return new GetDashboardHandler(source, PayrollTestSettings.CreateCalculator(), time);
    }

    [Fact]
    public async Task Totals_IncludeOnlyActiveEmployees()
    {
        var handler = CreateHandler(
            Person("A", "Sales", 4000m), Person("B", "Sales", 5000m), Person("C", "Finance", 9000m, active: false));

        var dashboard = (await handler.HandleAsync(null, CancellationToken.None)).Value;

        Assert.Equal("2026-03", dashboard.Period);
        Assert.Equal((3, 2, 1), (dashboard.TotalEmployees, dashboard.ActiveEmployees, dashboard.InactiveEmployees));
        Assert.Equal(9000m, dashboard.GrossPay);
        Assert.Equal(990m, dashboard.TotalDeductions);
        Assert.Equal(8010m, dashboard.NetPay);
        Assert.Equal(new DepartmentTotal("Sales", 2, 8010m), Assert.Single(dashboard.Departments));
    }

    [Fact]
    public async Task EmployeesHiredAfterTheMonth_AreNotPaidInIt()
    {
        var handler = CreateHandler(Person("Old", "Sales", 4000m, hireYear: 2024), Person("New", "Sales", 4000m, hireYear: 2026));

        var dashboard = (await handler.HandleAsync("2025-12", CancellationToken.None)).Value;

        Assert.Equal(4000m, dashboard.GrossPay);
    }

    [Fact]
    public async Task NegativePayslips_AreCountedForReviewAndLeftOutOfTotals()
    {
        var handler = CreateHandler(Person("Ok", "Sales", 4000m), Person("Over", "Sales", 1000m, other: 5000m));

        var dashboard = (await handler.HandleAsync(null, CancellationToken.None)).Value;

        Assert.Equal(1, dashboard.PayslipsToReview);
        Assert.Equal(4000m, dashboard.GrossPay);
    }

    [Fact]
    public async Task NoEmployees_ReturnsZeros()
    {
        var dashboard = (await CreateHandler().HandleAsync(null, CancellationToken.None)).Value;

        Assert.Equal(0m, dashboard.NetPay);
        Assert.Empty(dashboard.Departments);
    }

    [Theory]
    [InlineData("2026-04")]
    [InlineData("March")]
    public async Task FutureOrMalformedMonth_IsRejected(string month)
    {
        var result = await CreateHandler().HandleAsync(month, CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }
}
