using System.Security.Claims;
using EmPay.BuildingBlocks.Http;
using EmPay.BuildingBlocks.Security;
using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EmPay.Payroll.Features;

public static class PayrollEndpoints
{
    public static IEndpointRouteBuilder MapPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/employees/{id:guid}/payslip", async (Guid id, string? month,
                ClaimsPrincipal user, GetPayslipHandler handler, CancellationToken ct) =>
            {
                if (!user.CanViewEmployee(id))
                    return Results.Problem(statusCode: StatusCodes.Status403Forbidden,
                        detail: "You can only view your own payslip.");

                var result = await handler.HandleAsync(id, month, ct);
                return result.ToHttpResult(payslip => Results.Ok(payslip));
            })
            .WithTags("Payroll")
            .WithSummary("Get a monthly payslip")
            .WithDescription("Month uses the format yyyy-MM, for example 2026-03. HR can open any payslip. Employees can only open their own.")
            .RequireAuthorization()
            .Produces<Payslip>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        app.MapGet("/api/v1/dashboard", async (string? month, GetDashboardHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(month, ct);
                return result.ToHttpResult(dashboard => Results.Ok(dashboard));
            })
            .WithTags("Dashboard")
            .WithSummary("Get dashboard totals")
            .WithDescription("Employee counts and payroll totals for one month. Uses the current month when month is empty.")
            .RequireAuthorization(Policies.HrOnly)
            .Produces<Dashboard>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        return app;
    }
}
