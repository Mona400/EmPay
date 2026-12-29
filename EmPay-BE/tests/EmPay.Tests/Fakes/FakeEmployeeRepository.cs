using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;

namespace EmPay.Tests.Fakes;

public sealed class FakeEmployeeRepository : IEmployeeRepository
{
    public List<Employee> Employees { get; } = [];

    public Task<Employee?> FindAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Employees.FirstOrDefault(employee => employee.Id == id));

    public Task<PagedResult<Employee>> ListAsync(EmployeeFilter filter, CancellationToken ct)
    {
        IEnumerable<Employee> query = Employees;
        if (filter.Search is not null)
            query = query.Where(e => e.FullName.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));
        if (filter.Department is not null)
            query = query.Where(e => e.Department == filter.Department);

        var ordered = query.OrderBy(e => e.FullName).ToList();
        var items = ordered.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();
        return Task.FromResult(new PagedResult<Employee>(items, ordered.Count, filter.Page, filter.PageSize));
    }

    public Task<IReadOnlyList<Employee>> ListAllAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Employee>>(Employees.ToList());

    public Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<string>>(Employees.Select(e => e.Department).Distinct().Order().ToList());

    public Task<bool> EmailExistsAsync(string email, Guid? excludingId, CancellationToken ct) =>
        Task.FromResult(Employees.Any(e => e.Email == email && e.Id != excludingId));

    public Task AddAsync(Employee employee, CancellationToken ct)
    {
        Employees.Add(employee);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Employee employee, CancellationToken ct)
    {
        Employees.Remove(employee);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
}
