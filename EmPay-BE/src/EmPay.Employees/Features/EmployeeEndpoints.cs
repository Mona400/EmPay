using EmPay.BuildingBlocks.Http;
using EmPay.Employees.Domain;
using EmPay.Employees.Features.CreateEmployee;
using EmPay.Employees.Features.DeleteEmployee;
using EmPay.Employees.Features.GetEmployee;
using EmPay.Employees.Features.ListEmployees;
using EmPay.Employees.Features.UpdateEmployee;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EmPay.Employees.Features;

public static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        var employees = app.MapGroup("/api/v1/employees").WithTags("Employees");

        employees.MapGet("/", async (int? page, int? pageSize, string? search, string? department,
            ListEmployeesHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(
                new ListEmployeesQuery(page ?? 1, pageSize ?? 10, search, department), ct);
            return result.ToHttpResult(list => Results.Ok(list));
        });

        employees.MapGet("/{id:guid}", async (Guid id, GetEmployeeHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            return result.ToHttpResult(employee => Results.Ok(employee));
        });

        employees.MapPost("/", async (EmployeeData body, CreateEmployeeHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(body, ct);
            return result.ToHttpResult(employee =>
                Results.Created($"/api/v1/employees/{employee.Id}", employee));
        });

        employees.MapPut("/{id:guid}", async (Guid id, EmployeeData body, UpdateEmployeeHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, body, ct);
            return result.ToHttpResult(employee => Results.Ok(employee));
        });

        employees.MapDelete("/{id:guid}", async (Guid id, DeleteEmployeeHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            return result.IsSuccess ? Results.NoContent() : result.Error!.ToProblem();
        });

        return app;
    }
}
