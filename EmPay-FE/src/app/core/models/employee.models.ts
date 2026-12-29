export type EmployeeStatus = 'Active' | 'Inactive';

export interface Employee {
  id: string;
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseSalary: number;
  monthlyAllowances: number;
  status: EmployeeStatus;
}

export interface EmployeeInput {
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseSalary: number;
  monthlyAllowances: number;
  status: EmployeeStatus;
}

export interface EmployeeListParams {
  page: number;
  pageSize: number;
  search: string;
  department: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface Payslip {
  employeeId: string;
  employeeName: string;
  period: string;
  baseSalary: number;
  allowances: number;
  grossPay: number;
  incomeTax: number;
  socialInsurance: number;
  netPay: number;
}

/** RFC 7807 body returned by the API for every error. */
export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
}
