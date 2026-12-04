import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { WorkoutTrackingService } from '../../core/services/workout-tracking.service';
import { WorkoutHistoryPage, WorkoutHistoryStatus, WorkoutTrackingSummary } from '@gofit/shared/models/workout-tracking';
import { durationLabel, historyStatusLabel, isCancelledTracking, setsLabel } from '../../shared/utils/workout-tracking-labels';

@Component({
  selector: 'app-workout-history',
  standalone: true,
  imports: [DatePipe, RouterLink, MatButtonToggleModule, MatCard, MatCardContent, MatIcon, MatPaginator],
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
    return isCancelledTracking(tracking);
  }

  statusLabel(tracking: WorkoutTrackingSummary): string {
    return historyStatusLabel(tracking);
  }

  durationLabel(tracking: WorkoutTrackingSummary): string {
    return durationLabel(tracking);
  }

  setsLabel(tracking: WorkoutTrackingSummary): string {
    return setsLabel(tracking.setCount);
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
