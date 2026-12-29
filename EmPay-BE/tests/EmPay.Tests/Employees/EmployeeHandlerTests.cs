using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Domain;
using EmPay.Employees.Features.CreateEmployee;
using EmPay.Employees.Features.DeleteEmployee;
using EmPay.Employees.Features.ListEmployees;
using EmPay.Employees.Features.UpdateEmployee;
using EmPay.Tests.Fakes;
using Xunit;

namespace EmPay.Tests.Employees;

public class EmployeeHandlerTests
{
    private static readonly TimeProvider Clock = new FixedTimeProvider(new DateTimeOffset(2026, 3, 15, 0, 0, 0, TimeSpan.Zero));

    private static EmployeeData Data(string email, string name = "Omar Hassan") => new(
        name, email, "Engineer", "Engineering", new DateOnly(2023, 1, 2), 18000m, 1500m);

    private static async Task<Guid> SeedAsync(FakeEmployeeRepository repo, string email, string name = "Omar Hassan")
    {
        var result = await new CreateEmployeeHandler(repo, Clock).HandleAsync(Data(email, name), CancellationToken.None);
        return result.Value.Id;
    }

    [Fact]
    public async Task Create_DuplicateEmail_IsConflictAndNotStored()
    {
        var repo = new FakeEmployeeRepository();
        await SeedAsync(repo, "omar@empay.local");

        var result = await new CreateEmployeeHandler(repo, Clock)
            .HandleAsync(Data("OMAR@empay.local"), CancellationToken.None);

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        Assert.Single(repo.Employees);
    }

    [Fact]
    public async Task Update_ToEmailOfAnotherEmployee_IsRejectedAndLeavesEmployeeUnchanged()
    {
        var repo = new FakeEmployeeRepository();
        await SeedAsync(repo, "first@empay.local", "First");
        var secondId = await SeedAsync(repo, "second@empay.local", "Second");

        var result = await new UpdateEmployeeHandler(repo, Clock)
            .HandleAsync(secondId, Data("first@empay.local", "Renamed"), CancellationToken.None);

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        var stored = repo.Employees.Single(e => e.Id == secondId);
        Assert.Equal("second@empay.local", stored.Email);
        Assert.Equal("Second", stored.FullName);
    }

    [Fact]
    public async Task Update_KeepingOwnEmail_Succeeds()
    {
        var repo = new FakeEmployeeRepository();
        var id = await SeedAsync(repo, "own@empay.local");

        var result = await new UpdateEmployeeHandler(repo, Clock)
            .HandleAsync(id, Data("own@empay.local", "New Name"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("New Name", result.Value.FullName);
    }

    [Fact]
    public async Task Update_InvalidData_IsValidationErrorAndLeavesEmployeeUnchanged()
    {
        var repo = new FakeEmployeeRepository();
        var id = await SeedAsync(repo, "keep@empay.local", "Keep Me");

        var result = await new UpdateEmployeeHandler(repo, Clock)
            .HandleAsync(id, Data("keep@empay.local", "") , CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Equal("Keep Me", repo.Employees.Single().FullName);
    }

    [Fact]
    public async Task Update_UnknownEmployee_IsNotFound()
    {
        var result = await new UpdateEmployeeHandler(new FakeEmployeeRepository(), Clock)
            .HandleAsync(Guid.NewGuid(), Data("x@empay.local"), CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task Delete_RemovesEmployee()
    {
        var repo = new FakeEmployeeRepository();
        var id = await SeedAsync(repo, "gone@empay.local");

        var result = await new DeleteEmployeeHandler(repo).HandleAsync(id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(repo.Employees);
    }

    [Fact]
    public async Task Delete_UnknownEmployee_IsNotFound()
    {
        var result = await new DeleteEmployeeHandler(new FakeEmployeeRepository())
            .HandleAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task List_PaginatesAndSearches()
    {
        var repo = new FakeEmployeeRepository();
        for (var i = 1; i <= 12; i++)
            await SeedAsync(repo, $"user{i}@empay.local", $"Person {i:D2}");

        var handler = new ListEmployeesHandler(repo);
        var firstPage = await handler.HandleAsync(new ListEmployeesQuery(1, 5), CancellationToken.None);
        var search = await handler.HandleAsync(new ListEmployeesQuery(1, 10, Search: "person 1"), CancellationToken.None);

        Assert.Equal(5, firstPage.Value.Items.Count);
        Assert.Equal(12, firstPage.Value.TotalCount);
        Assert.Equal(3, firstPage.Value.TotalPages);
        Assert.Equal(3, search.Value.TotalCount);
    }

    [Fact]
    public async Task List_PageSizeAboveLimit_IsRejected()
    {
        var result = await new ListEmployeesHandler(new FakeEmployeeRepository())
            .HandleAsync(new ListEmployeesQuery(1, 500), CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }
}
