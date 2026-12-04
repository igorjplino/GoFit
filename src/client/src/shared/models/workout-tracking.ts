import { Workout } from './workout-plan';
import { Pagination } from './pagination';

export type WorkoutSetTracking = {
    /** Null once the exercise has been deleted; the set keeps its name. */
    exerciseId: string | null;
    exerciseName: string;
    repetitions: number;
    weight: number;
    order: number;
}

export type WorkoutTracking = {
    id: string;
    /** Null once the planned workout has been deleted; the tracking keeps its name. */
    workoutId: string | null;
    workoutName: string;
    workout: Workout | null;
    startWorkoutDate: string;
    endWorkoutDate?: string | null;
    cancelledDate?: string | null;
    note?: string | null;
    sets: WorkoutSetTracking[];
}

export type StartWorkoutTrackingRequest = {
    workoutId: string;
    note?: string | null;
}

export type WorkoutSetRequest = {
    repetitions: number;
    weight: number;
}

export type WorkoutTrackingSummary = {
    id: string;
    workoutId: string | null;
    workoutName: string;
    startWorkoutDate: string;
    endWorkoutDate?: string | null;
    cancelledDate?: string | null;
    note?: string | null;
    setCount: number;
}

/** Matches the backend's WorkoutHistoryStatus enum names. */
export type WorkoutHistoryStatus = 'All' | 'Completed' | 'Cancelled';

/** One page of history; the counts cover the whole history, not just this page. */
export type WorkoutHistoryPage = Pagination<WorkoutTrackingSummary> & {
    completedCount: number;
    cancelledCount: number;
}

export type PreviousSet = {
    repetitions: number;
    weight: number;
}

/** What the athlete did for one exercise last time: its sets from the latest finished workout that included it. */
export type PreviousExerciseSets = {
    exerciseId: string;
    workoutTrackingId: string;
    performedDate: string;
    /** In the order they were logged. */
    sets: PreviousSet[];
}
