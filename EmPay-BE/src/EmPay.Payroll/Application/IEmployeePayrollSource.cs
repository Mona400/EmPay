using EmPay.Payroll.Domain;

namespace EmPay.Payroll.Application;

/// <summary>
/// Port: the payroll module's only view of employees. The host implements it on top of the
/// Employees module, so the two modules never reference each other.
/// </summary>
public interface IEmployeePayrollSource
{
    Task<PayrollEmployee?> FindAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<PayrollEmployee>> ListAsync(CancellationToken ct);
}
