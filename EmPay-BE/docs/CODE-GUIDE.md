# Code guide

A short tour of the code in simple English. Read the files in this order.

## 1. `EmPay.Api/Program.cs`: the start

It reads the settings, registers the modules (`AddEmployees`, `AddIdentity`, `AddPayroll`), prepares the database, then maps the endpoints.
The order of `UseAuthentication` and `UseAuthorization` matters: first *who are you?*, then *are you allowed?*

## 2. `EmPay.Employees/Domain/Employee.cs`: an employee

The constructor is private. The only ways to create or change an employee are `Create` and `Update`, and both validate first.
So an invalid employee cannot exist.

## 3. `EmPay.Employees/Domain/EmployeeValidator.cs`: the rules

It collects **all** errors before returning, so the user can fix everything at once.

## 4. `EmPay.Employees/Features/CreateEmployee`: one use case

The handler creates the employee, checks that the email is unique, saves, and returns the result.
The email check is here, not in the validator, because it needs the database.

## 5. `EmPay.Payroll/Domain/PayrollCalculator.cs`: the main calculation

1. Gross pay = base salary + allowances.
2. Ask each deduction for its amount and round it.
3. Net pay = gross pay − all deductions.

The deductions are in the `Deductions` folder, one class each.

### Example: Omar Hassan

Base salary 18,000, allowances 1,500, other deductions 250. Gross pay is 19,500.

| Tax bracket | Taxed amount | Tax |
|---|---|---|
| 0 to 5,000 at 0% | 5,000 | 0 |
| 5,000 to 15,000 at 10% | 10,000 | 1,000 |
| Above 15,000 at 20% | 4,500 | 900 |
| **Total** | 19,500 | **1,900** |

Social insurance: 18,000 × 11% = 1,980, but the cap is **1,000**.
Net pay: 19,500 − 1,900 − 1,000 − 250 = **16,350**.

## 6. `EmPay.BuildingBlocks/Results`: success or error

A handler returns `Result<T>`: a value or an error. `ProblemResponses.cs` turns an error into an HTTP answer.

## 7. `EmPay.Identity`: sign in

`LoginHandler` finds the user, compares the password with its hash, and asks `JwtTokenIssuer` for a token.
The token contains the role and the employee id. The API checks its signature on every request.

## Questions to prepare

| Question | Short answer |
|---|---|
| Why `decimal` and not `double`? | `double` is not exact for values such as 0.1, so cents can be wrong. |
| What is dependency injection? | A class receives what it needs from outside. Tests can pass a fake instead of the real one. |
| Why a repository interface? | Handlers do not depend on SQL Server, so tests run without a database. |
| How do you add a new deduction? | One new class and one registration line. The calculator does not change. |
| What is a migration? | A versioned change to the database structure, kept in code. |
| Where are errors handled? | Expected errors return a `Result`. Unexpected ones are handled once in `Program.cs`. |
| How is an employee stopped from reading other payslips? | The API compares the employee id in the token with the id in the address. |
| 401 or 403? | 401: not signed in. 403: signed in, but not allowed. |
| Why is there no secret in Git? | Anyone with the repository could create valid tokens. |
| What would you improve next? | See "Known limitations" in the README. |
