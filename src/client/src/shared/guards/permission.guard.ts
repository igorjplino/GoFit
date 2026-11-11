import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../services/account.service';
import { APP_ROLE } from '../constants/app-role';

export function permissionGuard(permission: string): CanActivateFn {
  return (route, state) => {
    const accountService = inject(AccountService);
    const router = inject(Router);
    const appRole = inject(APP_ROLE);

    const user = accountService.currentUser();

    if (!user) {
      router.navigate(['/account/login'], { queryParams: { returnUrl: state.url } });
      return false;
    }

    if (user.role !== appRole || !accountService.hasPermission(permission)) {
      router.navigateByUrl('/forbidden');
      return false;
    }

    return true;
  };
}
