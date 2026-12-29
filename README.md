# EmPay

Employee management and monthly payroll.

| Folder | Content |
|---|---|
| [EmPay-BE](EmPay-BE) | API: ASP.NET Core (.NET 10), SQL Server, EF Core |
| [EmPay-FE](EmPay-FE) | Web client: Angular 22 |

## Screenshots

### HR

**Dashboard**

![Dashboard](images/dashboard.png)

**Employees**

![Employee list](images/employees.png)

**Payslip of any employee**

![Payslip](images/payslip.png)

**New employee, with validation messages**

![Employee form](images/employee-form.png)

### Employee

An employee sees only their own payslip.

![My payslip](images/my-payslip.png)

### Sign in and API

![Login](images/login.png)

![Swagger](images/swagger.png)

## Run it

You need the .NET 10 SDK, SQL Server and Node.js 24 (24.15 or newer).

**1. API**

```powershell
cd EmPay-BE
copy src\EmPay.Api\appsettings.Development.example.json src\EmPay.Api\appsettings.Development.json
dotnet run --project src/EmPay.Api
```

**2. Web client, in a second window**

```powershell
cd EmPay-FE
npm install
npm start
```

Open <http://localhost:4200>. Swagger is at <http://localhost:5000/swagger>.
Demo accounts and database settings are in the [API README](EmPay-BE/README.md).

## Documentation

- [Architecture](EmPay-BE/docs/ARCHITECTURE.md)
- [API](EmPay-BE/docs/API.md)
- [Database and migrations](EmPay-BE/docs/DATABASE.md)
- [Code guide](EmPay-BE/docs/CODE-GUIDE.md)
- [Web client](EmPay-FE/README.md)

## AI usage

This project was built with Claude.
