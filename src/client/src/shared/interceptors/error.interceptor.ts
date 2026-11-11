import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router, NavigationExtras } from '@angular/router';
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
        if (err.error.errors) {
          const modelStateErrors = [];
          for (const key in err.error.errors) {
            if (err.error.errors[key]) {
              modelStateErrors.push(err.error.errors[key])
            }
          }
          throw modelStateErrors.flat();
        } else {
          snackbar.error(err.error.title || err.error);
        }
      }
      if (err.status === 401) {
        snackbar.error(messagesFrom(err.error) || err.error?.title || 'Unauthorized');
      }
      if (err.status === 403) {
        snackbar.error(messagesFrom(err.error) || err.error?.title || 'Forbidden');
      }
      if (err.status === 404) {
        router.navigateByUrl('/not-found');
      }
      if (err.status >= 500) {
        snackbar.error(messagesFrom(err.error) || 'An unexpected error occurred');
      }
      return throwError(() => err)
    })
  )
};
