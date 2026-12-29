import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, Session } from '../models/auth.models';

const STORAGE_KEY = 'empay.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly current = signal<Session | null>(restoreSession());

  readonly session = this.current.asReadonly();
  readonly isHr = computed(() => this.current()?.role === 'HR');

  isSignedIn(): boolean {
    const session = this.current();
    return session !== null && isValid(session);
  }

  /** The first page for each role. */
  homeUrl(): string {
    return this.isHr() ? '/dashboard' : '/my-payslip';
  }

  login(request: LoginRequest): Observable<Session> {
    return this.http.post<Session>(`${environment.apiUrl}/api/v1/auth/login`, request).pipe(
      tap((session) => {
        this.current.set(session);
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
      })
    );
  }

  logout(): void {
    this.current.set(null);
    sessionStorage.removeItem(STORAGE_KEY);
    void this.router.navigateByUrl('/login');
  }
}

function isValid(session: Session): boolean {
  return new Date(session.expiresAt).getTime() > Date.now();
}

function restoreSession(): Session | null {
  const saved = sessionStorage.getItem(STORAGE_KEY);
  if (!saved) {
    return null;
  }
  try {
    const session = JSON.parse(saved) as Session;
    return isValid(session) ? session : null;
  } catch {
    return null;
  }
}
