using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Application;
using EmPay.Employees.Domain;
using Microsoft.EntityFrameworkCore;

namespace EmPay.Employees.Infrastructure;

public sealed class SqlServerEmployeeRepository(EmployeesDbContext db) : IEmployeeRepository
{
    public Task<Employee?> FindAsync(Guid id, CancellationToken ct) =>
        db.Employees.FirstOrDefaultAsync(employee => employee.Id == id, ct);

    public async Task<PagedResult<Employee>> ListAsync(EmployeeFilter filter, CancellationToken ct)
    {
        IQueryable<Employee> query = db.Employees.AsNoTracking();

        if (filter.Search is not null)
        {
            var pattern = $"%{EscapeLike(filter.Search)}%";
            query = query.Where(employee =>
                EF.Functions.Like(employee.FullName, pattern) || EF.Functions.Like(employee.Email, pattern));
        }

        if (filter.Department is not null)
            query = query.Where(employee => employee.Department == filter.Department);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(employee => employee.FullName)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Employee>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<Employee>> ListAllAsync(CancellationToken ct) =>
        await db.Employees.AsNoTracking().OrderBy(employee => employee.FullName).ToListAsync(ct);

    public async Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct) =>
        await db.Employees.Select(employee => employee.Department).Distinct().OrderBy(name => name).ToListAsync(ct);

    public Task<bool> EmailExistsAsync(string email, Guid? excludingId, CancellationToken ct) =>
        db.Employees.AnyAsync(employee => employee.Email == email && (excludingId == null || employee.Id != excludingId), ct);

    public Task AddAsync(Employee employee, CancellationToken ct)
    {
        db.Employees.Add(employee);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Employee employee, CancellationToken ct)
    {
        db.Employees.Remove(employee);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);

    private static string EscapeLike(string value) =>
        value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
}
