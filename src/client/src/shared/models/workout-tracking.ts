import { Workout } from './workout-plan';

export type WorkoutSetTracking = {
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
