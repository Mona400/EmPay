import { Routes } from '@angular/router';
import { EMPLOYEE_ROUTES } from './features/employees/employees.routes';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./layout/main-layout/main-layout.component').then(m => m.MainLayoutComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'employees' },
      ...EMPLOYEE_ROUTES
    ]
  },
  { path: '**', redirectTo: '' }
];
