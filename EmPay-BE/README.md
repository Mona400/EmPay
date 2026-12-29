# EmPay API

Employee management and monthly payroll. ASP.NET Core (.NET 10), SQL Server and EF Core.
The web client is in the `EmPay-FE` project.

## Run it

You need the .NET 10 SDK and SQL Server (LocalDB, Express or any other edition).

```powershell
copy src\EmPay.Api\appsettings.Development.example.json src\EmPay.Api\appsettings.Development.json
dotnet run --project src/EmPay.Api
```

Open <http://localhost:5000/swagger>. The first start creates the `EmPayDb` database, its tables and sample data.

If you do not use LocalDB, change `ConnectionStrings:EmPay` in `appsettings.Development.json`.
For SQL Server Express, use `Server=localhost\\SQLEXPRESS;Database=EmPayDb;Trusted_Connection=True;TrustServerCertificate=True`.

### Demo accounts

| Role | Email | Can do |
|---|---|---|
| HR | `hr@empay.local` | Everything |
| Employee | `omar.hassan@empay.local` | See only their own payslip |

Both use the password in `Seed:DemoPassword` (`EmPay-Demo-2026` in the example file).
These accounts are for local testing only. Without `Seed:DemoPassword`, the API creates no accounts and no sample data.

### Tests

```powershell
dotnet test
```

- `EmPay.Tests`: unit tests for payroll, validation, login and handlers. No database or network.
- `EmPay.IntegrationTests`: calls the real API in memory. SQLite replaces SQL Server.

## Documentation

| File | Content |
|---|---|
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Structure, design choices and how to extend it |
| [docs/API.md](docs/API.md) | Endpoints, examples and errors |
| [docs/DATABASE.md](docs/DATABASE.md) | Tables and migrations |
| [docs/CODE-GUIDE.md](docs/CODE-GUIDE.md) | Code walkthrough in simple English |

## Payroll rules

```
Gross pay        = base salary + monthly allowances
Income tax       = progressive tax on gross pay
Social insurance = base salary × rate, up to the monthly cap
Net pay          = gross pay − income tax − social insurance − other deductions
```

Tax brackets, insurance rate and cap are in the `Payroll` section of `appsettings.json`.
The API checks them at startup and stops with a clear message if they are wrong.

**Rounding:** each amount is rounded to 2 decimals, half away from zero, once, on its final value.

**Edge cases**

| Case | Result |
|---|---|
| Gross pay exactly on a bracket limit | The next bracket adds no tax |
| Zero allowances or zero other deductions | Allowed |
| Inactive employee | 409 |
| Future month, or a month before the hire month | 400 |
| Deductions higher than gross pay | 422. The dashboard counts it under "payslips to review" |

## Assumptions

- Amounts have no currency, and the rules do not follow a specific country.
- Tax is calculated on gross pay. Social insurance is not removed before tax.
- Allowances and other deductions are one fixed monthly amount per employee.
- The first month is paid in full, even when the hire date is in the middle of the month.
- Payslips use the employee's current salary. Salary history is not stored.
- An employee's payslips are available only while the employee is active.

## Configuration

| Setting | Meaning |
|---|---|
| `ConnectionStrings:EmPay` | SQL Server connection |
| `Jwt:Key` | Secret that signs access tokens. At least 32 characters |
| `Jwt:ExpiryMinutes` | How long a sign-in lasts. Default 60 |
| `Seed:DemoPassword` | Creates sample data and demo accounts when set |
| `Database:MigrateOnStartup` | Applies migrations at startup. Default `true` |
| `Cors:Origins` | Websites that may call the API |
| `Payroll` | Tax brackets, insurance rate and cap |

Secrets are never in `appsettings.json`. Use `appsettings.Development.json` (ignored by Git) on your computer
and environment variables on a server, for example `Jwt__Key`.

## External packages

| Package | Why |
|---|---|
| EF Core for SQL Server | Data access and migrations |
| JwtBearer | Checks access tokens. Security code should not be hand-written |
| Swashbuckle | Swagger page |
| xUnit, Mvc.Testing, EF Core SQLite | Tests only |

## Known limitations and next steps

- Salary history, so old payslips keep the salary of their month.
- Two requests with the same new email at the same moment: the database blocks the second one, but the API answers 500 instead of 409.
- User management screens, password change and a limit on failed sign-ins.
- Docker files are not included.

## AI usage

This project was built with Claude.
