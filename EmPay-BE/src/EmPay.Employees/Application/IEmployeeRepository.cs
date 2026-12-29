using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Domain;

namespace EmPay.Employees.Application;

public interface IEmployeeRepository
{
    Task<Employee?> FindAsync(Guid id, CancellationToken ct);

    Task<PagedResult<Employee>> ListAsync(EmployeeFilter filter, CancellationToken ct);

    Task<IReadOnlyList<Employee>> ListAllAsync(CancellationToken ct);

    Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct);

    Task<bool> EmailExistsAsync(string email, Guid? excludingId, CancellationToken ct);

    Task AddAsync(Employee employee, CancellationToken ct);

    Task RemoveAsync(Employee employee, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}

public sealed record EmployeeFilter(string? Search, string? Department, int Page, int PageSize);
