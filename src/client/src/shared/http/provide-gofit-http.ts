import { EnvironmentProviders } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from '../interceptors/auth.interceptor';
import { errorInterceptor } from '../interceptors/error.interceptor';
import { loadingInterceptor } from '../interceptors/loading.interceptor';

// The HttpClient setup both apps share.
export function provideGoFitHttp(): EnvironmentProviders {
  return provideHttpClient(withInterceptors([
    authInterceptor,
    errorInterceptor,
    loadingInterceptor
  ]));
}
