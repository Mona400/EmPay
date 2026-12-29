# Code guide

Every request follows the same path:

**Endpoint → Handler → Business rules → Database**

## Where to find things

| I want to see | File |
|---|---|
| How the API starts | `EmPay.Api/Program.cs` |
| Employee addresses (URLs) | `EmPay.Employees/Features/EmployeeEndpoints.cs` |
| Employee data | `EmPay.Employees/Domain/Employee.cs` |
| Employee rules | `EmPay.Employees/Domain/EmployeeValidator.cs` |
| Saving and searching | `EmPay.Employees/Infrastructure/SqlServerEmployeeRepository.cs` |
| Payslip calculation | `EmPay.Payroll/Domain/PayrollCalculator.cs` |
| Tax, insurance and other deductions | `EmPay.Payroll/Domain/Deductions` |
| Tax rates and insurance cap | `EmPay.Api/appsettings.json` |
| Login | `EmPay.Identity/Features/Login/Login.cs` |
| Tests | `tests` |

## Payslip example

Base salary 18,000, allowances 1,500, other deductions 250.

| Step | Calculation | Result |
|---|---|---|
| Gross pay | 18,000 + 1,500 | 19,500 |
| Income tax | 0 + 1,000 + 900 | 1,900 |
| Social insurance | 11% of 18,000 is 1,980, but the cap is 1,000 | 1,000 |
| Other deductions | Fixed amount | 250 |
| **Net pay** | 19,500 − 1,900 − 1,000 − 250 | **16,350** |

Income tax is calculated in parts:

| Part of gross pay | Rate | Tax |
|---|---|---|
| First 5,000 | 0% | 0 |
| Next 10,000 | 10% | 1,000 |
| Last 4,500 | 20% | 900 |
