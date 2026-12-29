using EmPay.Employees.Application;

namespace EmPay.Employees.Features.ListDepartments;

public sealed class ListDepartmentsHandler(IEmployeeRepository repository)
{
    public Task<IReadOnlyList<string>> HandleAsync(CancellationToken ct) => repository.ListDepartmentsAsync(ct);
}
