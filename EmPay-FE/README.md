# EmPay Web

Angular 22 client for the EmPay API.

## Run it

You need Node.js 24 (24.15 or newer), or 22 (22.22.3 or newer). Start the API first: see the `EmPay-BE` README.

```powershell
npm install
npm start
```

Open <http://localhost:4200> and sign in with a demo account from the API README.

| Command | Purpose |
|---|---|
| `npm start` | Run on your computer |
| `npm test` | Run the tests |
| `npm run build` | Production build in `dist/` |

The API address is in `src/environments/environment.ts`.

## Screens

| Address | Who | Purpose |
|---|---|---|
| `/login` | Everyone | Sign in |
| `/dashboard` | HR | First page: totals, charts and recent hires |
| `/employees` | HR | List, search, filter and delete |
| `/employees/new`, `/employees/:id/edit` | HR | Create and edit |
| `/employees/:id/payslip` | HR | Payslip of any employee |
| `/my-payslip` | Employee | Own payslip |

Every screen also works on phones.

## Structure

```
src/app
├── core/       API services, models, sign-in, guards (no screens)
├── layout/     sidebar, top bar and page frame
├── shared/     reusable parts: icons, charts, alert, logo
└── features/   one folder per screen
```

- **No business rules here.** The API calculates every amount.
- **State uses Angular signals.** No state library is needed for this size.
- **Colors, fonts and spacing** are variables in `src/styles.scss`. Change them there to restyle the whole app.
- **Charts and icons are small components**, so there is no chart or icon library.
- **Errors:** `core/errors/http-error.ts` reads Problem Details from the API. Field errors appear under the field.
- **Sign-in:** the token is kept in `sessionStorage`, so closing the tab signs the user out. Guards only choose the page. The API enforces permissions.

## External packages

| Package | Why |
|---|---|
| Angular, RxJS | Framework |
| Fontsource (DM Sans, JetBrains Mono) | Fonts are part of the build, so no request goes to another website |
| Vitest, jsdom | Tests only |

## Known limitations

- HR cannot create or manage user accounts from the web client yet.

## AI usage

This project was built with Claude.
