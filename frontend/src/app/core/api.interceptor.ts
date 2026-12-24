import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EMPTY, catchError } from 'rxjs';
import { AuthService } from './auth.service';

// Every API call passes through here: it adds the token on the way out and shows errors on the way back.
export const apiInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const snackBar = inject(MatSnackBar);

  const token = auth.user()?.token;
  if (token) {
    request = request.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }

  return next(request).pipe(
    catchError((error: HttpErrorResponse) => {
      const sessionEnded = error.status === 401 && !request.url.startsWith('/api/auth/');
      if (sessionEnded) {
        auth.logout();
      }

      const message = sessionEnded ? 'Your session has ended. Please log in again.' : getMessage(error);
      snackBar.open(message, 'Close', { duration: 6000 });

      // The user has seen the error, so end the call quietly. Components only handle success.
      return EMPTY;
    })
  );
};

function getMessage(error: HttpErrorResponse): string {
  // The API always sends JSON with an error. No body means the request never reached it.
  if (!error.error || error.status === 0) {
    return 'Cannot reach the server. Is the API running?';
  }

  // Validation errors look like { errors: { Email: ["..."] } }. Other errors only have a title.
  const fieldErrors = Object.values<string[]>(error.error?.errors ?? {}).flat();
  return fieldErrors[0] ?? error.error?.title ?? 'Something went wrong. Please try again.';
}
