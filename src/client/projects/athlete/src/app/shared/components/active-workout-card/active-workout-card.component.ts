import { Component, computed, input, output } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MatButton } from '@angular/material/button';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';

/** The athlete's workout in progress on Home. The plan's day carousel marks it the same way (outline, pill, progress bar). */
@Component({
  selector: 'app-active-workout-card',
  standalone: true,
  imports: [DatePipe, MatButton, MatCard, MatCardContent, MatIcon],
  templateUrl: './active-workout-card.component.html',
  styleUrl: './active-workout-card.component.scss'
})
export class ActiveWorkoutCardComponent {
  workoutName = input.required<string>();
  setsLogged = input.required<number>();
  /** Planned sets of the workout; without it the card shows only the logged count, with no progress bar. */
  plannedSets = input<number | null>(null);
  exerciseCount = input<number | null>(null);
  startedAt = input<string | null>(null);
  showContinue = input(true);

  open = output<void>();

  progressPercent = computed(() => {
    const planned = this.plannedSets();

    return planned ? Math.min(100, Math.round(this.setsLogged() / planned * 100)) : 0;
  });

  onOpen(event?: Event): void {
    event?.stopPropagation();
    this.open.emit();
  }

  onKeydown(event: Event): void {
    // Enter on the Continue button already fires its click.
    if (event.target === event.currentTarget) {
      this.onOpen();
    }
  }
}
