using EmPay.BuildingBlocks.Http;
using EmPay.Payroll.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EmPay.Payroll.Features;

public static class PayrollEndpoints
{
    public static IEndpointRouteBuilder MapPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/employees/{id:guid}/payslip", async (Guid id, string? month,
                GetPayslipHandler handler, CancellationToken ct) =>
            {
                var result = await handler.HandleAsync(id, month, ct);
                return result.ToHttpResult(payslip => Results.Ok(payslip));
            })
            .WithTags("Payroll");

        return app;
    }
}
