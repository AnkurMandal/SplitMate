import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

// Sends visitors without a valid login to the login page.
// This is only for a good user experience: the real protection is the token check in the API.
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isLoggedIn()) return true;

  auth.clearSession(); // Removes an expired login, so the header does not still show the user.
  return router.createUrlTree(['/login']);
};
