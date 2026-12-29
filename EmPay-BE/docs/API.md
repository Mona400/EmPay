# API

Base address: `http://localhost:5000`. Interactive version: <http://localhost:5000/swagger> (Development only).

| Method | Route | Who | Purpose |
|---|---|---|---|
| POST | `/api/v1/auth/login` | Everyone | Sign in |
| GET | `/api/v1/dashboard?month=2026-03` | HR | Totals for one month |
| GET | `/api/v1/employees?page=1&pageSize=10&search=&department=` | HR | List, search and filter |
| GET | `/api/v1/employees/departments` | HR | Department names |
| GET | `/api/v1/employees/{id}` | HR | One employee |
| POST | `/api/v1/employees` | HR | Create |
| PUT | `/api/v1/employees/{id}` | HR | Update all fields |
| DELETE | `/api/v1/employees/{id}` | HR | Delete permanently |
| GET | `/api/v1/employees/{id}/payslip?month=2026-03` | HR, or the employee | Payslip |
| GET | `/health` | Everyone | Is the API running? |

## Use Swagger

1. Open **POST /api/v1/auth/login**, press **Try it out**, enter a demo account and press **Execute**.
2. Copy the `accessToken` value from the response, without the quotes.
3. Press **Authorize** at the top, paste the token and confirm.
4. Try any other endpoint.

## Examples

**Sign in**

```http
POST /api/v1/auth/login
{ "email": "hr@empay.local", "password": "EmPay-Demo-2026" }
```

```json
{
  "accessToken": "eyJ...",
  "expiresAt": "2026-03-15T10:00:00+00:00",
  "displayName": "HR Admin",
  "email": "hr@empay.local",
  "role": "HR",
  "employeeId": null
}
```

Send the token with every other request: `Authorization: Bearer eyJ...`

**Create or update an employee**

```json
{
  "fullName": "Mona Ali",
  "email": "mona.ali@empay.local",
  "jobTitle": "Accountant",
  "department": "Finance",
  "hireDate": "2024-02-01",
  "baseSalary": 12000,
  "monthlyAllowances": 1000,
  "otherDeductions": 200,
  "status": "Active"
}
```

| Field | Rule |
|---|---|
| `fullName`, `jobTitle`, `department` | Required, up to 100 characters |
| `email` | Required, valid, unique, up to 254 characters |
| `hireDate` | Required, not in the future |
| `baseSalary` | Greater than 0, up to 2 decimals |
| `monthlyAllowances`, `otherDeductions` | 0 or more, up to 2 decimals |
| `status` | `Active` or `Inactive` |

**Payslip**

```json
{
  "employeeId": "22222222-2222-2222-2222-222222222222",
  "employeeName": "Omar Hassan",
  "period": "2026-03",
  "baseSalary": 18000,
  "allowances": 1500,
  "grossPay": 19500,
  "deductions": [
    { "code": "income_tax", "name": "Income tax", "amount": 1900 },
    { "code": "social_insurance", "name": "Social insurance", "amount": 1000 },
    { "code": "other", "name": "Other deductions", "amount": 250 }
  ],
  "totalDeductions": 3150,
  "netPay": 16350
}
```

## Errors

Every error uses Problem Details (RFC 7807). Errors from business rules also have a `code`, and field errors are listed in `errors`.

```json
{
  "title": "Validation failed",
  "status": 400,
  "detail": "One or more fields are invalid.",
  "errors": { "email": ["Email is required."] },
  "code": "validation_failed"
}
```

| Status | Meaning | `code` |
|---|---|---|
| 400 | Invalid input | `validation_failed` |
| 401 | Wrong email or password | `invalid_credentials` |
| 401 | Token missing or expired | none |
| 403 | Signed in, but not allowed | none |
| 404 | Employee not found | `not_found` |
| 409 | Email already used | `email_taken` |
| 409 | Payslip for an inactive employee | `employee_inactive` |
| 422 | Deductions are higher than gross pay | `negative_net_pay` |
| 500 | Unexpected error. Details are only in the log | none |
