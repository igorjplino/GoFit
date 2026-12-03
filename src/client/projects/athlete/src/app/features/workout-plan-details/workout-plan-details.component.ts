import { Component, OnInit, computed, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButton, MatIconButton } from '@angular/material/button';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialogComponent } from '@gofit/shared/components/confirm-dialog/confirm-dialog.component';
import { WorkoutPlanService } from '../../core/services/workout-plan.service';
import { WorkoutTrackingService } from '../../core/services/workout-tracking.service';
import { AccountService } from '@gofit/shared/services/account.service';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';
import { Permissions } from '@gofit/shared/constants/permissions';
import { Workout, WorkoutPlan } from '@gofit/shared/models/workout-plan';
import { ActiveWorkoutCardComponent } from '../../shared/components/active-workout-card/active-workout-card.component';

@Component({
  selector: 'app-workout-plan-details',
  standalone: true,
  imports: [
    DatePipe,
    RouterLink,
    MatCard,
    MatCardContent,
    MatButton,
    MatIconButton,
    MatIcon,
    ActiveWorkoutCardComponent
  ],
  templateUrl: './workout-plan-details.component.html',
  styleUrl: './workout-plan-details.component.scss'
})
export class WorkoutPlanDetailsComponent implements OnInit {
  private workoutPlanService = inject(WorkoutPlanService);
  private workoutTrackingService = inject(WorkoutTrackingService);
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private snack = inject(SnackbarService);
  private dialog = inject(MatDialog);
  accountService = inject(AccountService);
  permissions = Permissions;

  startingWorkoutId?: string;
  deleting = false;

  private planId?: string;

  workoutPlan?: WorkoutPlan;

  activeWorkout = this.workoutTrackingService.activeWorkout;

  // Any workout in progress locks creating and editing plans and workouts; the backend enforces the same rule.
  locked = computed(() => this.activeWorkout() !== null);

  ngOnInit(): void {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    this.planId = id;
    this.load();
    this.loadActiveWorkout();
  }

  exerciseCount(workout: Workout): number {
    return workout.workoutExercises?.length ?? 0;
  }

  plannedSetCount(workout: Workout): number {
    return (workout.workoutExercises ?? []).reduce((total, exercise) => total + (exercise.sets?.length ?? 0), 0);
  }

  /** The plan's workout that is in progress, or undefined when the active workout belongs to another plan. */
  activePlanWorkout(): Workout | undefined {
    const active = this.activeWorkout();
    if (!active?.workoutId) {
      return undefined;
    }

    return this.workoutPlan?.workouts.find(workout => workout.id === active.workoutId);
  }

  // --- Delete plan ---

  onDelete(): void {
    const plan = this.workoutPlan;
    if (!plan?.id || this.deleting || this.activePlanWorkout()) {
      return;
    }

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete workout plan',
        message: `Delete "${plan.title}" and its workouts? Your workout history is kept.`,
        confirmLabel: 'Delete'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) {
        return;
      }

      this.deleting = true;

      this.workoutPlanService.delete(plan.id!).subscribe({
        next: () => {
          this.snack.success('Workout plan deleted');
          this.router.navigateByUrl('/workout-plans');
        },
        error: errors => {
          this.deleting = false;
          // A 400 (a workout from this plan is in progress) arrives as the validation messages.
          if (Array.isArray(errors)) {
            this.snack.error(errors.join(' '));
          }
        }
      });
    });
  }

  // --- Workout cards ---

  onWorkoutClick(workout: Workout): void {
    if (!this.locked() && workout.id) {
      this.router.navigate(['/workouts', workout.id]);
    }
  }

  // --- Start workout ---

  isWorkoutActive(workout: Workout): boolean {
    return this.workoutTrackingService.activeWorkout()?.workoutId === workout.id;
  }

  onContinueWorkout(): void {
    const active = this.workoutTrackingService.activeWorkout();
    if (!active) {
      return;
    }

    this.router.navigateByUrl('/active-workout/' + active.id);
  }

  onStartWorkout(event: Event, workout: Workout): void {
    event.stopPropagation();
    event.preventDefault();

    if (!workout.id || this.startingWorkoutId || this.locked()) {
      return;
    }

    this.startingWorkoutId = workout.id;

    this.workoutTrackingService.getMine().subscribe({
      next: active => {
        if (active) {
          this.startingWorkoutId = undefined;
          this.snack.error('You already have an active workout in progress.');
          this.router.navigateByUrl('/active-workout/' + active.id);
          return;
        }

        this.workoutTrackingService.start({ workoutId: workout.id!, note: null }).subscribe({
          next: newId => {
            this.startingWorkoutId = undefined;
            this.router.navigateByUrl('/active-workout/' + newId);
          },
          error: () => this.startingWorkoutId = undefined
        });
      },
      error: () => this.startingWorkoutId = undefined
    });
  }

  private load(): void {
    if (!this.planId) {
      return;
    }

    this.workoutPlanService.getById(this.planId).subscribe({
      next: response => this.workoutPlan = response
    });
  }

  private loadActiveWorkout(): void {
    if (!this.accountService.hasPermission(this.permissions.Training.ViewWorkoutTracking)) {
      return;
    }

    this.workoutTrackingService.getMine().subscribe({ error: () => {} });
  }
}
