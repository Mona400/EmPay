using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;

namespace EmPay.Employees.Features.GetEmployee;

public sealed class GetEmployeeHandler(IEmployeeRepository repository)
{
    public async Task<Result<EmployeeDto>> HandleAsync(Guid id, CancellationToken ct)
    {
        var employee = await repository.FindAsync(id, ct);
        if (employee is null)
            return EmployeeErrors.NotFound();

        return employee.ToDto();
    }
}
