namespace EmPay.Payroll.Domain;

public sealed record PayrollEmployee(
    Guid Id,
    string FullName,
    string Department,
    bool IsActive,
    DateOnly HireDate,
    decimal BaseSalary,
    decimal MonthlyAllowances,
    decimal OtherDeductions)
{
    public bool IsOnPayroll(PayrollPeriod period) =>
        IsActive && PayrollPeriod.FromDate(HireDate).Index <= period.Index;
}

public sealed record DeductionLine(string Code, string Name, decimal Amount);

public sealed record Payslip(
    Guid EmployeeId,
    string EmployeeName,
    string Period,
    decimal BaseSalary,
    decimal Allowances,
    decimal GrossPay,
    IReadOnlyList<DeductionLine> Deductions,
    decimal TotalDeductions,
    decimal NetPay)
{
    public decimal AmountOf(string deductionCode) =>
        Deductions.Where(line => line.Code == deductionCode).Sum(line => line.Amount);
}
