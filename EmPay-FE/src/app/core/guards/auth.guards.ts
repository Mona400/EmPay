import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const signedInGuard: CanActivateFn = () =>
  inject(AuthService).isSignedIn() || inject(Router).parseUrl('/login');

export const signedOutGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return !auth.isSignedIn() || inject(Router).parseUrl(auth.homeUrl());
};

export const hrGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return auth.isHr() || inject(Router).parseUrl(auth.homeUrl());
};

export const homeGuard: CanActivateFn = () => inject(Router).parseUrl(inject(AuthService).homeUrl());
