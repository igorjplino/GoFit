import { Component, OnInit, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButton } from '@angular/material/button';
import { MatCard, MatCardContent } from '@angular/material/card';
import { WorkoutPlanService } from '../../core/services/workout-plan.service';
import { WorkoutTrackingService } from '../../core/services/workout-tracking.service';
import { WorkoutPlan } from '@gofit/shared/models/workout-plan';
import { AccountService } from '@gofit/shared/services/account.service';
import { Permissions } from '@gofit/shared/constants/permissions';

@Component({
  selector: 'app-workout-plan-list',
  standalone: true,
  imports: [RouterLink, MatButton, MatCard, MatCardContent],
  templateUrl: './workout-plan-list.component.html',
  styleUrl: './workout-plan-list.component.scss'
})
export class WorkoutPlanListComponent implements OnInit {
  private workoutPlanService = inject(WorkoutPlanService);
  private workoutTrackingService = inject(WorkoutTrackingService);
  accountService = inject(AccountService);
  permissions = Permissions;

  workoutPlans: WorkoutPlan[] = [];

  activeWorkout = this.workoutTrackingService.activeWorkout;

  // Any workout in progress locks creating plans; the backend enforces the same rule.
  locked = computed(() => this.activeWorkout() !== null);

  ngOnInit(): void {
    this.workoutPlanService.listMine().subscribe({
      next: response => this.workoutPlans = response
    });

    if (this.accountService.hasPermission(this.permissions.Training.ViewWorkoutTracking)) {
      this.workoutTrackingService.getMine().subscribe({ error: () => {} });
    }
  }

  exerciseCount(plan: WorkoutPlan): number {
    return plan.workouts?.[0]?.workoutExercises?.length ?? 0;
  }

  hasWorkoutInProgress(plan: WorkoutPlan): boolean {
    const workoutId = this.activeWorkout()?.workoutId;

    return !!workoutId && (plan.workouts ?? []).some(workout => workout.id === workoutId);
  }
}
