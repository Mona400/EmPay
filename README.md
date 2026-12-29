# EmPay

A small system to manage employees and calculate their monthly payslips.

- **EmPay-BE:** the API (.NET 10 and SQL Server)
- **EmPay-FE:** the website (Angular 22)

## Run it

You need the .NET 10 SDK, SQL Server and Node.js 24 (24.15 or newer).

**1. Start the API**

```powershell
cd EmPay-BE
copy src\EmPay.Api\appsettings.Development.example.json src\EmPay.Api\appsettings.Development.json
dotnet run --project src/EmPay.Api
```

The database and sample data are created automatically.
If you do not use LocalDB, first change the connection in `appsettings.Development.json`.

**2. Start the website in a second window**

```powershell
cd EmPay-FE
npm install
npm start
```

**3. Open <http://localhost:4200> and sign in**

| Role | Email | Password |
|---|---|---|
| HR | `hr@empay.local` | `EmPay-Demo-2026` |
| Employee | `omar.hassan@empay.local` | `EmPay-Demo-2026` |

These accounts are for local testing only.

## Screenshots

| Dashboard | Employees |
|---|---|
| ![Dashboard](images/dashboard.png) | ![Employees](images/employees.png) |

| Payslip (HR) | My payslip (employee) |
|---|---|
| ![Payslip](images/payslip.png) | ![My payslip](images/my-payslip.png) |

| New employee | Login |
|---|---|
| ![New employee](images/employee-form.png) | ![Login](images/login.png) |

## Read more

- [API: payroll rules, assumptions and main decisions](EmPay-BE/README.md)
- [Website](EmPay-FE/README.md)
- [Code guide](EmPay-BE/docs/CODE-GUIDE.md)
- [Architecture](EmPay-BE/docs/ARCHITECTURE.md)
- [API endpoints](EmPay-BE/docs/API.md)
- [Database](EmPay-BE/docs/DATABASE.md)

## Next steps

- Save each payslip and the salary history.
- Add screens to create user accounts.
- Add Docker.

## AI usage

I used Claude to help me during development. It wrote code, tests and documentation.
