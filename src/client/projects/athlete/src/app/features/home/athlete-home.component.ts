import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatButton } from '@angular/material/button';
import { of, switchMap } from 'rxjs';
import { AccountService } from '@gofit/shared/services/account.service';
import { WorkoutTrackingService } from '../../core/services/workout-tracking.service';
import { Permissions } from '@gofit/shared/constants/permissions';
import { Workout } from '@gofit/shared/models/workout-plan';
import { ActiveWorkoutCardComponent } from '../../shared/components/active-workout-card/active-workout-card.component';

@Component({
  selector: 'app-athlete-home',
  standalone: true,
  imports: [RouterLink, MatButton, ActiveWorkoutCardComponent],
  templateUrl: './athlete-home.component.html',
  styleUrl: './athlete-home.component.scss'
})
export class AthleteHomeComponent implements OnInit {
  accountService = inject(AccountService);
  workoutTrackingService = inject(WorkoutTrackingService);
  private router = inject(Router);
  permissions = Permissions;

  /** The planned workout behind the active one, for the card's "N of M sets" progress. */
  plannedWorkout = signal<Workout | null>(null);

  ngOnInit(): void {
    if (!this.accountService.hasPermission(this.permissions.Training.ViewWorkoutTracking)) {
      return;
    }

    // The active tracking carries no planned exercises, so the screen endpoint supplies them.
    // A tracking whose workout was deleted has no screen; the card then shows only the logged count.
    this.workoutTrackingService.getMine().pipe(
      switchMap(active => active?.workoutId ? this.workoutTrackingService.getScreen(active.id) : of(null))
    ).subscribe({
      next: screen => this.plannedWorkout.set(screen?.workout ?? null),
      error: () => {}
    });
  }

  plannedSetCount(workout: Workout | null): number | null {
    if (!workout) {
      return null;
    }

    return workout.workoutExercises.reduce((total, exercise) => total + exercise.sets.length, 0);
  }

  onContinueWorkout(id: string): void {
    this.router.navigate(['/active-workout', id]);
  }
}
