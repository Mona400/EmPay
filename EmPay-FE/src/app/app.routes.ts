import { Routes } from '@angular/router';
import { homeGuard, hrGuard, signedInGuard, signedOutGuard } from './core/guards/auth.guards';
import { EMPLOYEE_ROUTES } from './features/employees/employees.routes';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [signedOutGuard],
    loadComponent: () => import('./features/login/login.component').then((m) => m.LoginComponent)
  },
  {
    path: '',
    canActivate: [signedInGuard],
    loadComponent: () => import('./layout/main-layout/main-layout.component').then((m) => m.MainLayoutComponent),
    children: [
      { path: '', pathMatch: 'full', canActivate: [homeGuard], children: [] },
      {
        path: 'dashboard',
        canActivate: [hrGuard],
        data: { title: 'Dashboard' },
        loadComponent: () => import('./features/dashboard/dashboard.component').then((m) => m.DashboardComponent)
      },
      { path: 'employees', canActivate: [hrGuard], children: EMPLOYEE_ROUTES },
      {
        path: 'my-payslip',
        data: { title: 'My payslip' },
        loadComponent: () => import('./features/payslip/payslip.component').then((m) => m.PayslipComponent)
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
