export type Role = 'HR' | 'Employee';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface Session {
  accessToken: string;
  expiresAt: string;
  displayName: string;
  email: string;
  role: Role;
  employeeId: string | null;
}
