import { Routes } from '@angular/router';

const employeeForm = () => import('./employee-form/employee-form.component').then((m) => m.EmployeeFormComponent);

export const EMPLOYEE_ROUTES: Routes = [
  {
    path: '',
    data: { title: 'Employees' },
    loadComponent: () => import('./employee-list/employee-list.component').then((m) => m.EmployeeListComponent)
  },
  { path: 'new', data: { title: 'New employee' }, loadComponent: employeeForm },
  { path: ':id/edit', data: { title: 'Edit employee' }, loadComponent: employeeForm },
  {
    path: ':id/payslip',
    data: { title: 'Payslip' },
    loadComponent: () => import('../payslip/payslip.component').then((m) => m.PayslipComponent)
  }
];
