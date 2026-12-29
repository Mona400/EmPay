# EmPay Web

The website of EmPay, built with Angular 22.

## Run it

Start the API first. Then:

```powershell
npm install
npm start
```

Open <http://localhost:4200>. You need Node.js 24 (24.15 or newer).

Run the tests with `npm test`.

## Screens

| Screen | Who |
|---|---|
| Dashboard | HR |
| Employees: list, add, edit and delete | HR |
| Payslip of any employee | HR |
| My payslip | Employee |

## Folders in `src/app`

| Folder | Content |
|---|---|
| `core` | API calls, login and permissions |
| `layout` | Sidebar and top bar |
| `shared` | Reusable parts, such as icons |
| `features` | One folder per screen |

The website only shows data. The API does all calculations and checks all permissions.

## Limitation

HR cannot create user accounts from the website yet.

## AI usage

This project was built with Claude.
