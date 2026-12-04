type TrackingDates = {
  startWorkoutDate: string;
  endWorkoutDate?: string | null;
  cancelledDate?: string | null;
};

export function isCancelledTracking(tracking: TrackingDates): boolean {
  return !!tracking.cancelledDate;
}

/** For a past workout: Completed or Cancelled. */
export function historyStatusLabel(tracking: TrackingDates): string {
  return isCancelledTracking(tracking) ? 'Cancelled' : 'Completed';
}

/** "45 min" or "1h 5min"; empty until the workout has been finished. */
export function durationLabel(tracking: TrackingDates): string {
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

export function setsLabel(count: number): string {
  return `${count} ${count === 1 ? 'set' : 'sets'}`;
}
