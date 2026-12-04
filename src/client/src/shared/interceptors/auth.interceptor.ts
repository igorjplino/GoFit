import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { APP_ROLE } from '../constants/app-role';

// Both apps run on the same host, so cookies alone cannot tell them apart. The header names the app,
// and the API reads only that app's session cookie.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const appRole = inject(APP_ROLE);

  const clonedRequest = req.clone({
    withCredentials: true,
    setHeaders: { 'X-GoFit-App': appRole }
  });

  return next(clonedRequest);
};
