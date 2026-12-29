using EmPay.Employees.Domain;
using Xunit;

namespace EmPay.Tests.Employees;

public class EmployeeValidationTests
{
    private static readonly DateOnly Today = new(2026, 3, 15);

    private static EmployeeData ValidData() => new(
        "Sara Ahmed", "sara@empay.local", "HR Manager", "Human Resources",
        new DateOnly(2021, 3, 15), 25000m, 3000m);

    [Fact]
    public void ValidData_HasNoErrors()
    {
        Assert.False(EmployeeValidator.Validate(ValidData(), Today).Any);
    }

    [Fact]
    public void MissingFullName_IsRejected()
    {
        var data = ValidData() with { FullName = "   " };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void FullNameOver100Characters_IsRejected()
    {
        var data = ValidData() with { FullName = new string('a', 101) };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void FullNameExactly100Characters_IsAccepted()
    {
        var data = ValidData() with { FullName = new string('a', 100) };

        Assert.False(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void InvalidEmail_IsRejected()
    {
        var data = ValidData() with { Email = "not-an-email" };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void HireDateToday_IsAccepted()
    {
        var data = ValidData() with { HireDate = Today };

        Assert.False(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void HireDateInFuture_IsRejected()
    {
        var data = ValidData() with { HireDate = Today.AddDays(1) };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void MissingHireDate_IsRejected()
    {
        var data = ValidData() with { HireDate = default };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void ZeroSalary_IsRejected()
    {
        var data = ValidData() with { BaseSalary = 0m };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void SalaryWithThreeDecimals_IsRejected()
    {
        var data = ValidData() with { BaseSalary = 1000.123m };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void NegativeAllowances_AreRejected()
    {
        var data = ValidData() with { MonthlyAllowances = -1m };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(10.001)]
    public void InvalidOtherDeductions_AreRejected(double amount)
    {
        var data = ValidData() with { OtherDeductions = (decimal)amount };

        Assert.True(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void ZeroAllowances_AreAccepted()
    {
        var data = ValidData() with { MonthlyAllowances = 0m };

        Assert.False(EmployeeValidator.Validate(data, Today).Any);
    }

    [Fact]
    public void EmailIsNormalizedToLowerCaseAndTrimmed()
    {
        var employee = Employee.Create(Guid.NewGuid(), ValidData() with { Email = "  Sara@EMPAY.local " }, Today).Value;

        Assert.Equal("sara@empay.local", employee.Email);
    }
}
