using EmPay.BuildingBlocks.Http;
using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Security;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;
using EmPay.Employees.Features.CreateEmployee;
using EmPay.Employees.Features.DeleteEmployee;
using EmPay.Employees.Features.GetEmployee;
using EmPay.Employees.Features.ListDepartments;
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
        var employees = app.MapGroup("/api/v1/employees")
            .WithTags("Employees")
            .RequireAuthorization(Policies.HrOnly)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        employees.MapGet("/", async (int? page, int? pageSize, string? search, string? department,
                ListEmployeesHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(
                    new ListEmployeesQuery(page ?? 1, pageSize ?? 10, search, department), ct);
                return result.ToHttpResult(list => Results.Ok(list));
            })
            .WithSummary("List employees")
            .WithDescription("Paged list. Search matches the name or email. Department must match exactly.")
            .Produces<PagedResult<EmployeeDto>>()
            .ProducesValidationProblem();

        employees.MapGet("/departments", async (ListDepartmentsHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.HandleAsync(ct)))
            .WithSummary("List department names")
            .WithDescription("Every department that has at least one employee.")
            .Produces<IReadOnlyList<string>>();

        employees.MapGet("/{id:guid}", async (Guid id, GetEmployeeHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(id, ct);
                return result.ToHttpResult(employee => Results.Ok(employee));
            })
            .WithSummary("Get one employee")
            .Produces<EmployeeDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        employees.MapPost("/", async (EmployeeData body, CreateEmployeeHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(body, ct);
                return result.ToHttpResult(employee =>
                    Results.Created($"/api/v1/employees/{employee.Id}", employee));
            })
            .WithSummary("Create an employee")
            .Produces<EmployeeDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        employees.MapPut("/{id:guid}", async (Guid id, EmployeeData body, UpdateEmployeeHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(id, body, ct);
                return result.ToHttpResult(employee => Results.Ok(employee));
            })
            .WithSummary("Update an employee")
            .WithDescription("Replaces every field of the employee.")
            .Produces<EmployeeDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        employees.MapDelete("/{id:guid}", async (Guid id, DeleteEmployeeHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(id, ct);
                return result.IsSuccess ? Results.NoContent() : result.Error!.ToProblem();
            })
            .WithSummary("Delete an employee")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
