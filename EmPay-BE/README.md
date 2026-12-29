# EmPay API

Employee management and payroll calculation API. ASP.NET Core (.NET 10), SQL Server via EF Core.

## Setup (Windows, PowerShell)

Prerequisites: .NET 10 SDK and SQL Server LocalDB (installed with Visual Studio or SQL Server Express).

```powershell
cd EmPay-BE
dotnet test                                  # unit tests, no database needed
dotnet run --project src/EmPay.Api           # API on http://localhost:5000
```

On first start the API creates the `EmPay` database and inserts three sample employees.
The connection string is in `src/EmPay.Api/appsettings.json` under `ConnectionStrings:EmPay`.
Point it at another SQL Server instance there if needed.

## Endpoints

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/v1/employees?page=1&pageSize=10&search=&department=` | Paged list with search by name or email and filter by department |
| GET | `/api/v1/employees/{id}` | One employee |
| POST | `/api/v1/employees` | Create employee (201) |
| PUT | `/api/v1/employees/{id}` | Replace employee fields |
| DELETE | `/api/v1/employees/{id}` | Hard delete (204) |
| GET | `/api/v1/employees/{id}/payslip?month=2026-03` | Monthly payslip |
| GET | `/health` | Health check |

Errors use RFC 7807 Problem Details with HTTP status codes 400 (validation), 404, 409 (duplicate email, inactive employee).
Validation failures include an `errors` object keyed by field name, and every error has a `code` extension.

## Architecture

```
src/
  EmPay.BuildingBlocks/  Result, Error, ValidationErrors, PagedResult, ProblemDetails mapping, TimeProvider helper
  EmPay.Employees/       Employees module: Domain (Employee, validation rules), Application (repository port, DTO),
                         Features (one folder per use case: handler + endpoints), Infrastructure (EF Core, SQL Server, seed)
  EmPay.Payroll/         Payroll module: Domain (settings, period, calculator, payslip), Application (handler, employee port), Features
  EmPay.Api/             Host: composition, configuration, startup. Adapter that connects Payroll to Employees
tests/
  EmPay.Tests/           xUnit tests: payroll maths, settings validation, employee rules, handlers with a fake repository
```

Decisions:
- **Business rules live in the domain.** `Employee.Create`/`Update` and `PayrollCalculator` have no HTTP or database references, so they run in plain unit tests.
- **Vertical slices.** Each use case is a folder with its handler and its endpoint mapping. Adding a feature means adding a folder.
- **Modules do not reference each other.** Payroll reads employees through its own `IEmployeePayrollSource` port. The API project implements that port on top of the Employees repository.
- **Repository abstraction.** Handlers depend on `IEmployeeRepository`. The SQL Server implementation can be swapped for a fake in tests.
- **Money is `decimal`**, never `double`, so amounts are exact. Values are stored as `decimal(18,2)`.
- **Validation is in one place per layer.** Input rules live in `EmployeeValidator`. Uniqueness is checked in the handler because it needs the database. Global errors go through the ProblemDetails mapping.
- **Tax brackets, social insurance rate and cap are configuration** in `appsettings.json`, validated at startup. Invalid configuration stops the app with a clear message.
- **Minimal API endpoints** use only the ASP.NET Core framework, so the API needs no NuGet packages beyond EF Core.

## Payroll rules

- `Gross = base salary + monthly allowances`.
- `Income tax` is progressive over gross pay. Each bracket taxes only the slice of income inside it. The default brackets are 0% up to 5,000, 10% from 5,000 to 15,000, and 20% above 15,000.
- `Social insurance = min(base salary × rate, monthly cap)`. The default rate is 11% with a cap of 1,000. It applies to base salary only, not allowances.
- `Net = gross − income tax − social insurance`.
- **Rounding:** every amount is rounded to 2 decimals, half away from zero, once on its final value. Tax is summed unrounded across brackets, then rounded once.
- **Edge cases:** an income exactly on a bracket boundary pays no tax on the next bracket. Zero allowances are allowed. Inactive employees get a 409. A month before the hire month or after the current month gets a 400. A month must use the `yyyy-MM` format.

## Assumptions

- Amounts are currency-neutral. The rules are not tied to any country.
- Tax applies to gross pay. Social insurance is not deducted before tax.
- There are no other deductions in this version. The payslip has no field for them yet.
- Payslips are only issued for active employees. The data has no termination date, so historical payslips for inactive staff are not supported.
- Allowances are one fixed monthly amount per employee.
- Authentication is not implemented (optional task 5). Every endpoint is open.

## Known limitations and next steps

- **Migrations.** Startup uses `EnsureCreated` and seeds sample data. Before the schema changes, add EF Core migrations with `dotnet ef migrations add Initial`.
- **Concurrent duplicate emails.** The uniqueness check runs before the insert. A unique index guards the database, but a race between two requests would surface as a 500. Catch `DbUpdateException` and map it to 409.
- **Authentication.** Next step: JWT with HR and Employee roles, enforced in the endpoints. Employees would only see their own payslip.
- **Tests.** The API endpoints and SQL Server repository have no automated tests yet. Next step: `WebApplicationFactory` integration tests against a test database.
- **Observability and CI.** Add a GitHub Actions workflow running `dotnet test`, and structured logging.

## AI usage

This project was built with Claude. Keep the exported chat transcript in an `/ai-usage` folder as the assessment asks.
