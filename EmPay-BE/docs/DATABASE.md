# Database

SQL Server, managed by EF Core migrations.

## Tables

**Employees**

| Column | Type | Note |
|---|---|---|
| Id | uniqueidentifier | Primary key |
| FullName, JobTitle, Department | nvarchar(100) | |
| Email | nvarchar(254) | Unique |
| HireDate | date | |
| BaseSalary, MonthlyAllowances, OtherDeductions | decimal(18,2) | |
| Status | nvarchar(20) | `Active` or `Inactive` |

**Users**

| Column | Type | Note |
|---|---|---|
| Id | uniqueidentifier | Primary key |
| Email | nvarchar(254) | Unique |
| DisplayName | nvarchar(100) | |
| Role | nvarchar(20) | `HR` or `Employee` |
| PasswordHash | nvarchar(200) | Never the password itself |
| EmployeeId | uniqueidentifier, optional | The employee record of this account |

`Users.EmployeeId` has no foreign key on purpose, because the modules own their tables separately.
Payslips are calculated when requested and are not stored.

## Migrations

Each module has its own `DbContext`, migrations folder and history table.

| Module | Folder | History table |
|---|---|---|
| Employees | `src/EmPay.Employees/Infrastructure/Migrations` | `__EFMigrationsHistory_Employees` |
| Identity | `src/EmPay.Identity/Infrastructure/Migrations` | `__EFMigrationsHistory_Identity` |

The API applies new migrations when it starts. To do it separately, set `Database:MigrateOnStartup` to `false`.

Install the tool once:

```powershell
dotnet tool install --global dotnet-ef
```

Create a migration after you change an entity:

```powershell
dotnet ef migrations add AddPhoneNumber --context EmployeesDbContext --project src/EmPay.Employees --startup-project src/EmPay.Api --output-dir Infrastructure/Migrations
```

For the Identity module, use `--context IdentityDbContext --project src/EmPay.Identity`.

See the SQL without running it:

```powershell
dotnet ef migrations script --context EmployeesDbContext --project src/EmPay.Employees --startup-project src/EmPay.Api
```

## Sample data

When `Seed:DemoPassword` is set and a table is empty, the API adds 10 employees and 2 accounts.
To start again, delete the `EmPayDb` database and start the API.
