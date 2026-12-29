export type Role = 'HR' | 'Employee';

export interface LoginRequest {
  email: string;
  password: string;
}

/** Response of POST /auth/login. The browser keeps it as the current session. */
export interface Session {
  accessToken: string;
  expiresAt: string;
  displayName: string;
  email: string;
  role: Role;
  employeeId: string | null;
}
