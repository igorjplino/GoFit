import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from '../services/account.service';

/** Only signed-out users may open the account pages (login, register); anyone else goes home. */
export const guestGuard: CanActivateFn = () => {
  const accountService = inject(AccountService);
  const router = inject(Router);

  return accountService.currentUser() ? router.createUrlTree(['/']) : true;
};
