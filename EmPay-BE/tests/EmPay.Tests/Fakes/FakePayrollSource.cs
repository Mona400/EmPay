using EmPay.Payroll.Application;
using EmPay.Payroll.Domain;

namespace EmPay.Tests.Fakes;

public sealed class FakePayrollSource : IEmployeePayrollSource
{
    public List<PayrollEmployee> Employees { get; } = [];

    public Task<PayrollEmployee?> FindAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Employees.FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<PayrollEmployee>> ListAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<PayrollEmployee>>(Employees);
}
