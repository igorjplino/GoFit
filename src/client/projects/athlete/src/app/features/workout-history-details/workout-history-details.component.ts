import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatIconButton } from '@angular/material/button';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';
import { WorkoutTrackingService } from '../../core/services/workout-tracking.service';
import { WorkoutSetTracking, WorkoutTracking } from '@gofit/shared/models/workout-tracking';
import { durationLabel, historyStatusLabel, isCancelledTracking } from '../../shared/utils/workout-tracking-labels';

type LoggedExerciseGroup = {
  key: string;
  exerciseName: string;
  sets: WorkoutSetTracking[];
};

@Component({
  selector: 'app-workout-history-details',
  standalone: true,
  imports: [DatePipe, DecimalPipe, RouterLink, MatIconButton, MatCard, MatCardContent, MatIcon],
  templateUrl: './workout-history-details.component.html'
})
export class WorkoutHistoryDetailsComponent implements OnInit {
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private workoutTrackingService = inject(WorkoutTrackingService);

  tracking = signal<WorkoutTracking | null>(null);

  isCancelled = computed(() => {
    const track = this.tracking();
    return !!track && isCancelledTracking(track);
  });

  statusLabel = computed(() => {
    const track = this.tracking();
    return track ? historyStatusLabel(track) : '';
  });

  duration = computed(() => {
    const track = this.tracking();
    return track && !this.isCancelled() ? durationLabel(track) : '';
  });

  /** Total weight moved: the sum of weight × reps over every logged set. */
  volume = computed(() => (this.tracking()?.sets ?? []).reduce((total, set) => total + set.weight * set.repetitions, 0));

  // Consecutive sets of the same exercise form one group, in the order they were logged.
  exerciseGroups = computed<LoggedExerciseGroup[]>(() => {
    const sets = [...(this.tracking()?.sets ?? [])].sort((a, b) => a.order - b.order);
    const groups: LoggedExerciseGroup[] = [];

    for (const set of sets) {
      const key = set.exerciseId ?? set.exerciseName;
      const lastGroup = groups[groups.length - 1];

      if (lastGroup && lastGroup.key === key) {
        lastGroup.sets.push(set);
      } else {
        groups.push({ key, exerciseName: set.exerciseName, sets: [set] });
      }
    }

    return groups;
  });

  ngOnInit(): void {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    this.workoutTrackingService.getById(id).subscribe({
      next: tracking => {
        // A workout still in progress belongs on the active-workout page, not in history.
        if (!tracking.endWorkoutDate && !tracking.cancelledDate) {
          this.router.navigate(['/active-workout', tracking.id], { replaceUrl: true });
          return;
        }

        this.tracking.set(tracking);
      }
    });
  }
}
