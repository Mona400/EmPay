export interface DeductionLine {
  code: string;
  name: string;
  amount: number;
}

export interface Payslip {
  employeeId: string;
  employeeName: string;
  period: string;
  baseSalary: number;
  allowances: number;
  grossPay: number;
  deductions: DeductionLine[];
  totalDeductions: number;
  netPay: number;
}

export interface Dashboard {
  period: string;
  totalEmployees: number;
  activeEmployees: number;
  inactiveEmployees: number;
  payslipsToReview: number;
  grossPay: number;
  totalDeductions: number;
  netPay: number;
  deductions: DeductionLine[];
  departments: { department: string; employees: number; netPay: number }[];
  hiresPerYear: { year: number; count: number }[];
  recentHires: { id: string; fullName: string; department: string; hireDate: string }[];
}
