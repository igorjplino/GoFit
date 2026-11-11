import { InjectionToken } from '@angular/core';

// The role this app is built for. Each app provides it in app.config.ts; the backend enforces the same
// boundary with its /api/admin and /api/athlete route groups.
export const APP_ROLE = new InjectionToken<string>('APP_ROLE');
