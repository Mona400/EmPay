using EmPay.Payroll.Domain;

namespace EmPay.Payroll.Application;

public interface IEmployeePayrollSource
{
    Task<PayrollEmployee?> FindAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<PayrollEmployee>> ListAsync(CancellationToken ct);
}
