export type EmployeeStatus = 'Active' | 'Inactive';

export interface EmployeeInput {
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseSalary: number;
  monthlyAllowances: number;
  otherDeductions: number;
  status: EmployeeStatus;
}

export interface Employee extends EmployeeInput {
  id: string;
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

export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
}
