import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { authInterceptor } from '../interceptors/auth.interceptor';
import { Role, Session } from '../models/auth.models';
import { AuthService } from './auth.service';
import { EmployeeApiService } from './employee-api.service';

function session(role: Role, minutes = 60): Session {
  return {
    accessToken: 'token-123', expiresAt: new Date(Date.now() + minutes * 60_000).toISOString(),
    displayName: 'Test', email: 'test@empay.local', role, employeeId: null
  };
}

describe('AuthService', () => {
  let auth: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: 'login', children: [] }]),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting()
      ]
    });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  function signIn(response: Session): void {
    auth.login({ email: response.email, password: 'secret' }).subscribe();
    http.expectOne((request) => request.url.endsWith('/auth/login')).flush(response);
  }

  it('sends HR to the dashboard and employees to their payslip', () => {
    signIn(session('HR'));
    expect(auth.homeUrl()).toBe('/dashboard');

    signIn(session('Employee'));
    expect(auth.homeUrl()).toBe('/my-payslip');
  });

  it('does not accept an expired session', () => {
    signIn(session('HR', -1));

    expect(auth.isSignedIn()).toBe(false);
  });

  it('sends the token, and signs out when the API answers 401', () => {
    signIn(session('HR'));
    TestBed.inject(EmployeeApiService).departments().subscribe({ error: () => undefined });

    const request = http.expectOne((r) => r.url.endsWith('/departments'));
    expect(request.request.headers.get('Authorization')).toBe('Bearer token-123');
    request.flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(auth.isSignedIn()).toBe(false);
  });
});
