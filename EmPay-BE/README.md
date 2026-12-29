# EmPay API

The back end of EmPay: .NET 10, SQL Server and EF Core.

## Run it

```powershell
copy src\EmPay.Api\appsettings.Development.example.json src\EmPay.Api\appsettings.Development.json
dotnet run --project src/EmPay.Api
```

Open <http://localhost:5000/swagger>.

The example file uses LocalDB. For SQL Server Express, change the connection to:

```
Server=localhost\\SQLEXPRESS;Database=EmPayDb;Trusted_Connection=True;TrustServerCertificate=True
```

Run the tests with `dotnet test`. They do not need SQL Server.

## Payroll rules

```
Gross     = base salary + allowances
Tax       = 0% up to 5,000, then 10% up to 15,000, then 20%
Insurance = 11% of base salary, maximum 1,000
Net       = gross - tax - insurance - other deductions
```

The rates and limits are examples. You can change them in `appsettings.json`.

**Rounding:** each final amount is rounded to 2 decimals. Half a cent is rounded up (0.005 becomes 0.01).

A payslip is not created when:

- the employee is inactive
- the month is in the future, or before the hire month
- the deductions are higher than the gross pay

## Assumptions

- There is no currency and no specific country.
- Tax is calculated on the full gross pay, before insurance is removed.
- The first month is paid in full.
- Payslips always use the current salary, also for old months.

## Main decisions

- **Separate modules** for employees, payroll and login, so each one can change alone.
- **One class per deduction**, so a new deduction does not change the calculator.
- **Secrets are not in Git.** They are in `appsettings.Development.json`, which Git ignores.
- **Few packages:** EF Core (database), JwtBearer (login tokens), Swashbuckle (Swagger) and xUnit (tests).

More details: [architecture](docs/ARCHITECTURE.md), [endpoints](docs/API.md), [database](docs/DATABASE.md), [code guide](docs/CODE-GUIDE.md).

## Limitations and next steps

- Save each payslip and the salary history.
- Add screens to create user accounts and change passwords.
- Limit failed sign-ins.
- If two people save the same new email at the same moment, the second one gets a general error.
- Add Docker.

## AI usage

This project was built with Claude.
