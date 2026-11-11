import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { SnackbarService } from '../services/snackbar.service';

// FastEndpoints returns { errors: { propertyName: [message, ...] } } for every failure it sends,
// including the 401/403/500 produced by the backend's result mapping.
function messagesFrom(error: any): string {
  if (!error?.errors) {
    return '';
  }

  return Object.values(error.errors).flat().join(' ');
}

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const snackbar = inject(SnackbarService);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 400) {
        // Validation failures reach the caller as a flat string[] so forms can list them.
        if (err.error?.errors) {
          return throwError(() => Object.values(err.error.errors).flat() as string[]);
        }

        snackbar.error(err.error?.title || 'The request could not be completed');
      }
      if (err.status === 401) {
        snackbar.error(messagesFrom(err.error) || err.error?.title || 'Unauthorized');
      }
      if (err.status === 403) {
        snackbar.error(messagesFrom(err.error) || err.error?.title || 'Forbidden');
      }
      if (err.status === 404) {
        // Only a page load goes to the not-found page. A save or delete on something that is gone
        // keeps the user where they are.
        if (req.method === 'GET') {
          router.navigateByUrl('/not-found');
        } else {
          snackbar.error('This item no longer exists.');
        }
      }
      if (err.status >= 500) {
        snackbar.error(messagesFrom(err.error) || 'An unexpected error occurred');
      }
      return throwError(() => err);
    })
  );
};
