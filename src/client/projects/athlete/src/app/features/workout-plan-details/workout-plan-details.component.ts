import { Component, ElementRef, Injector, OnInit, afterNextRender, computed, inject, signal, viewChild } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { catchError, forkJoin, of } from 'rxjs';
import { CdkDrag, CdkDragDrop, CdkDragHandle, CdkDropList, moveItemInArray } from '@angular/cdk/drag-drop';
import { LiveAnnouncer } from '@angular/cdk/a11y';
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
import { PlannedSetGroup, groupPlannedSets } from './planned-set-groups';

type PlanDayExercise = {
  name: string;
  groups: PlannedSetGroup[];
};

/** A workout of the plan, shown as one day of the carousel. Day numbers follow the plan's order. */
type PlanDay = {
  workout: Workout;
  number: number;
  exerciseCount: number;
  setCount: number;
  exercises: PlanDayExercise[];
};

@Component({
  selector: 'app-workout-plan-details',
  standalone: true,
  imports: [
    DatePipe,
    DecimalPipe,
    RouterLink,
    CdkDropList,
    CdkDrag,
    CdkDragHandle,
    MatCard,
    MatCardContent,
    MatButton,
    MatIconButton,
    MatIcon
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
  private liveAnnouncer = inject(LiveAnnouncer);
  private injector = inject(Injector);
  accountService = inject(AccountService);
  permissions = Permissions;

  startingWorkoutId?: string;
  deleting = false;

  plan = signal<WorkoutPlan | undefined>(undefined);

  days = computed<PlanDay[]>(() => (this.plan()?.workouts ?? []).map((workout, index) => toPlanDay(workout, index)));

  /** The day the carousel shows. */
  selectedIndex = signal(0);

  reordering = signal(false);
  reorderDraft = signal<Workout[]>([]);
  savingOrder = signal(false);

  activeWorkout = this.workoutTrackingService.activeWorkout;

  // Any workout in progress locks creating and editing plans and workouts; the backend enforces the same rule.
  locked = computed(() => this.activeWorkout() !== null);

  /** The plan's day that is in progress, or undefined when the active workout belongs to another plan. */
  activePlanDay = computed(() => this.days().find(day => this.isWorkoutActive(day.workout)));

  activePlanWorkout = computed(() => this.activePlanDay()?.workout);

  private track = viewChild<ElementRef<HTMLElement>>('track');
  private dayTabs = viewChild<ElementRef<HTMLElement>>('dayTabs');
  private scrollFrame = 0;

  ngOnInit(): void {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    // ?workout=<id> opens the carousel on that workout, e.g. when coming back from editing it.
    const requestedWorkoutId = this.activatedRoute.snapshot.queryParamMap.get('workout');

    const active$ = this.accountService.hasPermission(this.permissions.Training.ViewWorkoutTracking)
      ? this.workoutTrackingService.getMine().pipe(catchError(() => of(null)))
      : of(null);

    forkJoin({ plan: this.workoutPlanService.getById(id), active: active$ }).subscribe({
      next: ({ plan, active }) => {
        this.plan.set(plan);
        this.showDay(this.indexOfWorkout(requestedWorkoutId ?? active?.workoutId));
      }
    });
  }

  isWorkoutActive(workout: Workout): boolean {
    return !!workout.id && this.activeWorkout()?.workoutId === workout.id;
  }

  activeProgressPercent(day: PlanDay): number {
    const logged = this.activeWorkout()?.sets?.length ?? 0;

    return day.setCount ? Math.min(100, Math.round(logged / day.setCount * 100)) : 0;
  }

  // --- Carousel ---

  goToDay(index: number): void {
    const count = this.days().length;
    if (!count) {
      return;
    }

    const target = Math.max(0, Math.min(count - 1, index));
    this.selectedIndex.set(target);
    this.scrollTrackTo(target, this.scrollBehavior());
    this.revealDayTab(target, this.scrollBehavior());
  }

  previousDay(): void {
    this.goToDay(this.selectedIndex() - 1);
  }

  nextDay(): void {
    this.goToDay(this.selectedIndex() + 1);
  }

  /** Follows swipes and native scrolling: the slide nearest the middle of the track becomes the selected day. */
  onTrackScroll(): void {
    if (this.scrollFrame) {
      return;
    }

    this.scrollFrame = requestAnimationFrame(() => {
      this.scrollFrame = 0;

      const index = this.nearestSlideIndex();
      if (index !== null && index !== this.selectedIndex()) {
        this.selectedIndex.set(index);
        this.revealDayTab(index, this.scrollBehavior());
      }
    });
  }

  // --- Reorder days ---

  startReorder(): void {
    const plan = this.plan();
    if (!plan || this.locked() || plan.workouts.length < 2) {
      return;
    }

    this.reorderDraft.set([...plan.workouts]);
    this.reordering.set(true);
  }

  onReorderDrop(event: CdkDragDrop<Workout[]>): void {
    this.moveInDraft(event.previousIndex, event.currentIndex);
  }

  moveDay(index: number, offset: -1 | 1): void {
    this.moveInDraft(index, index + offset);
  }

  cancelReorder(): void {
    this.closeReorder();
  }

  saveOrder(): void {
    const plan = this.plan();
    const draft = this.reorderDraft();
    if (!plan || this.savingOrder()) {
      return;
    }

    const unchanged = draft.every((workout, index) => workout.id === plan.workouts[index]?.id);
    if (unchanged) {
      this.closeReorder();
      return;
    }

    this.savingOrder.set(true);

    this.workoutPlanService.reorderWorkouts(plan.id, draft.map(workout => workout.id!)).subscribe({
      next: () => {
        this.savingOrder.set(false);
        this.plan.set({ ...plan, workouts: draft.map((workout, index) => ({ ...workout, order: index })) });
        this.snack.success('Workout order saved');
        this.closeReorder();
      },
      error: errors => {
        this.savingOrder.set(false);
        // A 400 (e.g. a workout started meanwhile) arrives as the validation messages.
        if (Array.isArray(errors)) {
          this.snack.error(errors.join(' '));
        }
      }
    });
  }

  // --- Delete plan ---

  onDelete(): void {
    const plan = this.plan();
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

      this.workoutPlanService.delete(plan.id).subscribe({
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

  // --- Start workout ---

  onContinueWorkout(): void {
    const active = this.workoutTrackingService.activeWorkout();
    if (!active) {
      return;
    }

    this.router.navigateByUrl('/active-workout/' + active.id);
  }

  onStartWorkout(workout: Workout): void {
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

  // --- Helpers ---

  private moveInDraft(from: number, to: number): void {
    const draft = [...this.reorderDraft()];
    if (from === to || to < 0 || to >= draft.length) {
      return;
    }

    const moved = draft[from];
    moveItemInArray(draft, from, to);
    this.reorderDraft.set(draft);
    this.liveAnnouncer.announce(`${moved.name} moved to day ${to + 1}`);
  }

  /** Leaves reorder mode and brings the carousel back on the same workout, wherever it now sits. */
  private closeReorder(): void {
    const selectedId = this.days()[this.selectedIndex()]?.workout.id;

    this.reordering.set(false);
    this.showDay(this.indexOfWorkout(selectedId));
  }

  /** Selects a day without animation once the carousel is rendered. */
  private showDay(index: number): void {
    this.selectedIndex.set(index);

    afterNextRender(() => {
      this.scrollTrackTo(index, 'auto');
      this.revealDayTab(index, 'auto');
    }, { injector: this.injector });
  }

  private indexOfWorkout(workoutId: string | null | undefined): number {
    const index = workoutId ? this.days().findIndex(day => day.workout.id === workoutId) : -1;

    return Math.max(0, index);
  }

  private scrollTrackTo(index: number, behavior: ScrollBehavior): void {
    const track = this.track()?.nativeElement;
    const slide = track?.children.item(index) as HTMLElement | null | undefined;
    if (!track || !slide) {
      return;
    }

    track.scrollTo({ left: slide.offsetLeft - (track.clientWidth - slide.offsetWidth) / 2, behavior });
  }

  private nearestSlideIndex(): number | null {
    const track = this.track()?.nativeElement;
    if (!track) {
      return null;
    }

    const middle = track.scrollLeft + track.clientWidth / 2;
    let nearest: number | null = null;
    let nearestDistance = Number.POSITIVE_INFINITY;

    Array.from(track.children).forEach((child, index) => {
      const slide = child as HTMLElement;
      const distance = Math.abs(slide.offsetLeft + slide.offsetWidth / 2 - middle);

      if (distance < nearestDistance) {
        nearest = index;
        nearestDistance = distance;
      }
    });

    return nearest;
  }

  /** Scrolls the day picker sideways (never the page) so the selected day's button is visible. */
  private revealDayTab(index: number, behavior: ScrollBehavior): void {
    const row = this.dayTabs()?.nativeElement;
    const tab = row?.children.item(index) as HTMLElement | null | undefined;
    if (!row || !tab) {
      return;
    }

    const margin = 16;
    const start = tab.offsetLeft;
    const end = start + tab.offsetWidth;

    if (start < row.scrollLeft + margin) {
      row.scrollTo({ left: start - margin, behavior });
    } else if (end > row.scrollLeft + row.clientWidth - margin) {
      row.scrollTo({ left: end - row.clientWidth + margin, behavior });
    }
  }

  private scrollBehavior(): ScrollBehavior {
    return matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth';
  }
}

function toPlanDay(workout: Workout, index: number): PlanDay {
  const exercises = workout.workoutExercises ?? [];

  return {
    workout,
    number: index + 1,
    exerciseCount: exercises.length,
    setCount: exercises.reduce((total, exercise) => total + (exercise.sets?.length ?? 0), 0),
    exercises: exercises.map(exercise => ({
      name: exercise.exerciseName || 'Exercise',
      groups: groupPlannedSets(exercise.sets ?? [])
    }))
  };
}
