using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EmPay.Employees.Infrastructure;
using EmPay.Identity.Infrastructure;
using Xunit;

namespace EmPay.IntegrationTests;

public class ApiTests(EmPayApiFactory api) : IClassFixture<EmPayApiFactory>
{
    private const string OtherEmployeeId = "11111111-1111-1111-1111-111111111111";

    private static object NewEmployee(string email, decimal salary = 8000m) => new
    {
        fullName = "Test Person", email, jobTitle = "Tester", department = "Quality",
        hireDate = "2024-01-01", baseSalary = salary, monthlyAllowances = 500m, otherDeductions = 100m, status = "Active"
    };

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>();

    [Theory]
    [InlineData("/api/v1/employees")]
    [InlineData("/api/v1/dashboard")]
    [InlineData("/api/v1/employees/" + OtherEmployeeId + "/payslip?month=2026-03")]
    public async Task WithoutToken_ReturnsUnauthorizedProblem(string url)
    {
        var response = await api.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task WrongPassword_ReturnsUnauthorized()
    {
        var response = await api.CreateClient().PostAsJsonAsync(
            "/api/v1/auth/login", new { email = DemoUsers.HrEmail, password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("invalid_credentials", (await ReadAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Employee_CanOnlyOpenTheirOwnPayslip()
    {
        var client = await api.SignInAsync(DemoUsers.EmployeeEmail);

        var own = await client.GetAsync($"/api/v1/employees/{EmployeeSeed.DemoEmployeeId}/payslip?month=2026-03");
        var other = await client.GetAsync($"/api/v1/employees/{OtherEmployeeId}/payslip?month=2026-03");
        var list = await client.GetAsync("/api/v1/employees");

        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal(16350m, (await ReadAsync(own)).GetProperty("netPay").GetDecimal());
        Assert.Equal(HttpStatusCode.Forbidden, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
    }

    [Fact]
    public async Task Hr_CanCreateReadUpdateAndDelete()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var created = await client.PostAsJsonAsync("/api/v1/employees", NewEmployee("crud@empay.local"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var url = created.Headers.Location!.ToString();

        var updated = await client.PutAsJsonAsync(url, NewEmployee("crud@empay.local", 9000m));
        Assert.Equal(9000m, (await ReadAsync(updated)).GetProperty("baseSalary").GetDecimal());

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task InvalidEmployee_ReturnsErrorsPerField()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var response = await client.PostAsJsonAsync("/api/v1/employees", new { fullName = "", hireDate = "2999-01-01" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await ReadAsync(response)).GetProperty("errors");
        foreach (var field in new[] { "fullName", "email", "hireDate", "baseSalary" })
            Assert.True(errors.TryGetProperty(field, out _), field);
    }

    [Fact]
    public async Task BrokenJson_ReturnsBadRequestProblem()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var response = await client.PostAsync("/api/v1/employees", new StringContent("{", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task DuplicateEmail_ReturnsConflict()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var response = await client.PostAsJsonAsync("/api/v1/employees", NewEmployee(DemoUsers.EmployeeEmail));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task List_SearchesAndPages()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var search = await client.GetFromJsonAsync<JsonElement>("/api/v1/employees?search=omar");
        var page = await client.GetFromJsonAsync<JsonElement>("/api/v1/employees?page=2&pageSize=4");

        Assert.Equal(1, search.GetProperty("totalCount").GetInt32());
        Assert.Equal(4, page.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Departments_AreDistinct()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var names = await client.GetFromJsonAsync<string[]>("/api/v1/employees/departments");

        Assert.Contains("Engineering", names!);
        Assert.Equal(names!.Distinct().Count(), names!.Length);
    }

    [Fact]
    public async Task Dashboard_TotalsAreConsistent()
    {
        var client = await api.SignInAsync(DemoUsers.HrEmail);

        var dashboard = await client.GetFromJsonAsync<JsonElement>("/api/v1/dashboard?month=2026-03");

        Assert.Equal(
            dashboard.GetProperty("grossPay").GetDecimal() - dashboard.GetProperty("totalDeductions").GetDecimal(),
            dashboard.GetProperty("netPay").GetDecimal());
    }

    [Fact]
    public async Task Swagger_DescribesEveryEndpoint()
    {
        var document = await api.CreateClient().GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");

        var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();
        Assert.Contains("/api/v1/auth/login", paths);
        Assert.Contains("/api/v1/employees", paths);
        Assert.Contains("/api/v1/employees/{id}", paths);
        Assert.Contains("/api/v1/employees/{id}/payslip", paths);
        Assert.Contains("/api/v1/dashboard", paths);
    }
}
