using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;

namespace EmPay.Employees.Features.DeleteEmployee;

public sealed class DeleteEmployeeHandler(IEmployeeRepository repository)
{
    public async Task<Result> HandleAsync(Guid id, CancellationToken ct)
    {
        var employee = await repository.FindAsync(id, ct);
        if (employee is null)
            return EmployeeErrors.NotFound();

        await repository.RemoveAsync(employee, ct);
        await repository.SaveChangesAsync(ct);
        return Result.Success();
    }
}
