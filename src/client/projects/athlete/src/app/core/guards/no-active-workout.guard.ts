import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { WorkoutTrackingService } from '../services/workout-tracking.service';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';

/**
 * Keeps the athlete out of the plan and workout editors while a workout is in progress.
 * The backend rejects those changes anyway; this only spares a form that can't be saved.
 */
export const noActiveWorkoutGuard: CanActivateFn = () => {
  const workoutTrackingService = inject(WorkoutTrackingService);
  const router = inject(Router);
  const snack = inject(SnackbarService);

  return workoutTrackingService.getMine().pipe(
    map(active => {
      if (!active) {
        return true;
      }

      snack.error('Finish or cancel your workout in progress before changing your workout plans.');

      // A deep link has no page to stay on, so it lands on the plan list.
      return router.navigated ? false : router.parseUrl('/workout-plans');
    }),
    catchError(() => of(true))
  );
};
