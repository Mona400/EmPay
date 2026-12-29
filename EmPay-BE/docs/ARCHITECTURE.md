# Architecture

EmPay is a **modular monolith**: one application, split into modules with clear borders.

```mermaid
flowchart LR
  Web[EmPay web] -->|HTTP + token| Api[EmPay.Api]
  Api --> Employees[EmPay.Employees]
  Api --> Payroll[EmPay.Payroll]
  Api --> Identity[EmPay.Identity]
  Employees --> Shared[EmPay.BuildingBlocks]
  Payroll --> Shared
  Identity --> Shared
  Employees --> Db[(SQL Server)]
  Identity --> Db
```

| Project | Job |
|---|---|
| `EmPay.Api` | Starts the application and connects the modules |
| `EmPay.Employees` | Employee data and rules |
| `EmPay.Payroll` | Payslips, deductions and dashboard totals. Has no database |
| `EmPay.Identity` | Accounts, passwords and access tokens |
| `EmPay.BuildingBlocks` | Small shared parts: results, errors, roles, time |

## Layers inside a module

| Folder | Content | Knows about |
|---|---|---|
| `Domain` | Business rules | Nothing else |
| `Application` | Interfaces the module needs, and data it returns | Domain |
| `Features` | Use cases and their endpoints | Domain, Application |
| `Infrastructure` | EF Core, SQL Server, tokens | Domain, Application |

In Payroll, the use cases are in `Application` and only the endpoints are in `Features`.

## What happens in a request

```mermaid
sequenceDiagram
  participant W as Web
  participant E as Endpoint
  participant H as GetPayslipHandler
  participant S as IEmployeePayrollSource
  participant C as PayrollCalculator
  W->>E: GET /employees/{id}/payslip?month=2026-03
  E->>E: May this user see this employee?
  E->>H: Handle(id, month)
  H->>S: Find employee
  H->>H: Check month and status
  H->>C: Calculate
  C-->>H: Payslip
  H-->>E: Result (payslip or error)
  E-->>W: 200, or Problem Details
```

## Design choices

**Business rules are plain C#.** The calculator and the employee rules do not use HTTP or a database, so tests are fast and simple.

**Modules do not call each other.** Payroll asks for employees through its own interface, `IEmployeePayrollSource`.
`EmPay.Api` implements it. Payroll could become a separate service without changing its rules.

**Each deduction is a class.** `PayrollCalculator` receives a list of `IPayrollDeduction`. A new deduction does not change the calculator (Open/Closed principle).

**Expected problems are results, not exceptions.** Handlers return `Result<T>`. One method, `ToHttpResult`, turns errors into status codes.
Unexpected exceptions are handled once in `Program.cs`, so handlers have no `try/catch`.

**Money is `decimal`.** `double` cannot store values such as 0.1 exactly, which causes wrong cents.

**Time is injected.** Handlers use `TimeProvider`, so a test can choose today's date.

**Permissions are checked by the API.** Employee and dashboard endpoints need the HR role. The payslip endpoint also lets employees open their own record. The web client only hides buttons.

**Passwords are hashed** with ASP.NET Core's `PasswordHasher` (PBKDF2). A wrong password and an unknown email give the same answer.

## How to extend it

**New deduction type**
1. Add a class in `EmPay.Payroll/Domain/Deductions` that implements `IPayrollDeduction`.
2. Register it in `PayrollModule`.

It then appears on every payslip and is included in the dashboard totals.

**New tax rules:** change `Payroll:TaxBrackets` in `appsettings.json`.

**New module, such as leave or attendance**
1. Create `EmPay.Leave` with the same folders.
2. Add `AddLeave` and `MapLeaveEndpoints`, and call them in `Program.cs`.
3. Give it its own `DbContext` and migration history table.
