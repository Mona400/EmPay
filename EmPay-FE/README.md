# EmPay Web

Angular 22 client for the EmPay API. Lists, creates, edits and deletes employees, and shows monthly payslips.

## Setup (Windows, PowerShell)

Prerequisites: Node.js 22 or newer.

```powershell
cd EmPay-FE
npm install
npm start                      # http://localhost:4200
npm run build                  # production build into dist/
```

Start the API first (see `EmPay-BE/README.md`). The API address is in `src/environments/environment.ts`
(`apiUrl`, default `http://localhost:5000`). The API allows `http://localhost:4200` by default.

## Structure

```
src/app
├── core/        models, HTTP error mapping, API services (no UI)
├── layout/      main layout with top navigation
├── shared/      reusable alert component
└── features/
    └── employees/
        ├── employee-list/      search, department filter, pagination, delete with confirmation
        ├── employee-form/      create and edit with client and server validation
        └── employee-payslip/   monthly payslip view
```

- Screens are lazy-loaded standalone components. Routes are in `app.routes.ts` and `features/employees/employees.routes.ts`.
- Server validation errors (`errors` in the Problem Details body) are shown under the matching field.
- Client validation mirrors the server rules: required fields, lengths, email format, hire date not in the future, salary above zero.

## Not yet covered

- Front-end component tests (optional in the brief). Add them with Vitest or Karma.
- Authentication. The UI has no login.
