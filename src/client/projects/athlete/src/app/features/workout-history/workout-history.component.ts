import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { WorkoutTrackingService } from '../../core/services/workout-tracking.service';
import { WorkoutHistoryPage, WorkoutHistoryStatus, WorkoutTrackingSummary } from '@gofit/shared/models/workout-tracking';

@Component({
  selector: 'app-workout-history',
  standalone: true,
  imports: [DatePipe, RouterLink, MatButtonToggleModule, MatCard, MatCardContent, MatPaginator],
  templateUrl: './workout-history.component.html',
  styleUrl: './workout-history.component.scss'
})
export class WorkoutHistoryComponent implements OnInit {
  private workoutTrackingService = inject(WorkoutTrackingService);

  page = signal<WorkoutHistoryPage | null>(null);
  status = signal<WorkoutHistoryStatus>('All');
  pageNumber = 1;
  pageSize = 10;
  readonly pageSizeOptions = [10, 20, 50];

  // The counts come from the server and cover the whole history, whichever page is shown.
  completedCount = computed(() => this.page()?.completedCount ?? 0);
  cancelledCount = computed(() => this.page()?.cancelledCount ?? 0);
  totalCount = computed(() => this.completedCount() + this.cancelledCount());

  ngOnInit(): void {
    this.load();
  }

  onStatusChange(status: WorkoutHistoryStatus): void {
    this.status.set(status);
    this.pageNumber = 1;
    this.load();
  }

  onPage(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.load();
  }

  isCancelled(tracking: WorkoutTrackingSummary): boolean {
    return !!tracking.cancelledDate;
  }

  statusLabel(tracking: WorkoutTrackingSummary): string {
    return this.isCancelled(tracking) ? 'Cancelled' : 'Completed';
  }

  durationLabel(tracking: WorkoutTrackingSummary): string {
    if (!tracking.endWorkoutDate) {
      return '';
    }

    const start = new Date(tracking.startWorkoutDate).getTime();
    const end = new Date(tracking.endWorkoutDate).getTime();
    const minutes = Math.max(0, Math.round((end - start) / 60000));

    if (minutes < 60) {
      return `${minutes} min`;
    }

    return `${Math.floor(minutes / 60)}h ${minutes % 60}min`;
  }

  setsLabel(tracking: WorkoutTrackingSummary): string {
    return `${tracking.setCount} ${tracking.setCount === 1 ? 'set' : 'sets'}`;
  }

  private load(): void {
    this.workoutTrackingService.listHistory({
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      status: this.status()
    }).subscribe({
      next: response => this.page.set(response)
    });
  }
}
