using EmPay.BuildingBlocks.Results;
using EmPay.BuildingBlocks.Time;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;

namespace EmPay.Employees.Features.UpdateEmployee;

public sealed class UpdateEmployeeHandler(IEmployeeRepository repository, TimeProvider time)
{
    public async Task<Result<EmployeeDto>> HandleAsync(Guid id, EmployeeData request, CancellationToken ct)
    {
        var employee = await repository.FindAsync(id, ct);
        if (employee is null)
            return EmployeeErrors.NotFound();

        var today = time.Today();
        var normalized = request.Normalized();

        // Validate before the uniqueness check so a rejected update never reaches the stored entity.
        var validationError = EmployeeValidator.Validate(normalized, today).ToError();
        if (validationError is not null)
            return validationError;

        if (await repository.EmailExistsAsync(normalized.Email!, id, ct))
            return EmployeeErrors.DuplicateEmail();

        var updated = employee.Update(normalized, today);
        if (!updated.IsSuccess)
            return updated.Error!;

        await repository.SaveChangesAsync(ct);
        return employee.ToDto();
    }
}
