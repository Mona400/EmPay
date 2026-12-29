namespace EmPay.Payroll.Domain;

public sealed record PayrollEmployee(
    Guid Id,
    string FullName,
    bool IsActive,
    DateOnly HireDate,
    decimal BaseSalary,
    decimal MonthlyAllowances);

public sealed record Payslip(
    Guid EmployeeId,
    string EmployeeName,
    string Period,
    decimal BaseSalary,
    decimal Allowances,
    decimal GrossPay,
    decimal IncomeTax,
    decimal SocialInsurance,
    decimal NetPay);
