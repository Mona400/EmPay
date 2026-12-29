using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Time;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;

namespace EmPay.Employees.Features.CreateEmployee;

public sealed class CreateEmployeeHandler(IEmployeeRepository repository, TimeProvider time)
{
    public async Task<Result<EmployeeDto>> HandleAsync(EmployeeData request, CancellationToken ct)
    {
        var created = Employee.Create(Guid.NewGuid(), request, time.Today());
        if (!created.IsSuccess)
            return created.Error!;

        var employee = created.Value;
        if (await repository.EmailExistsAsync(employee.Email, null, ct))
            return EmployeeErrors.DuplicateEmail();

        await repository.AddAsync(employee, ct);
        await repository.SaveChangesAsync(ct);
        return employee.ToDto();
    }
}
