using EmPay.BuildingBlocks.Results;
using EmPay.Employees.Application;

namespace EmPay.Employees.Features.ListEmployees;

public sealed record ListEmployeesQuery(int Page = 1, int PageSize = 10, string? Search = null, string? Department = null);

public sealed class ListEmployeesHandler(IEmployeeRepository repository)
{
    public const int MaxPageSize = 100;

    public async Task<Result<PagedResult<EmployeeDto>>> HandleAsync(ListEmployeesQuery query, CancellationToken ct)
    {
        var errors = new ValidationErrors();
        if (query.Page < 1)
            errors.Add("page", "Page must be 1 or greater.");
        if (query.PageSize < 1 || query.PageSize > MaxPageSize)
            errors.Add("pageSize", $"Page size must be between 1 and {MaxPageSize}.");

        var error = errors.ToError();
        if (error is not null)
            return error;

        var filter = new EmployeeFilter(
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            string.IsNullOrWhiteSpace(query.Department) ? null : query.Department.Trim(),
            query.Page,
            query.PageSize);

        var page = await repository.ListAsync(filter, ct);
        var items = page.Items.Select(employee => employee.ToDto()).ToList();
        return new PagedResult<EmployeeDto>(items, page.TotalCount, page.Page, page.PageSize);
    }
}
