/** Matches the backend's MuscleGroup enum names. */
export type MuscleGroup =
    | 'Chest'
    | 'Back'
    | 'Shoulders'
    | 'Biceps'
    | 'Triceps'
    | 'Forearms'
    | 'Core'
    | 'Quads'
    | 'Hamstrings'
    | 'Glutes'
    | 'Calves'
    | 'FullBody';

/** Matches the backend's ExerciseCategory enum names. */
export type ExerciseCategory = 'Strength' | 'Cardio' | 'Mobility' | 'Plyometric';

export const MUSCLE_GROUPS: { value: MuscleGroup; label: string }[] = [
    { value: 'Chest', label: 'Chest' },
    { value: 'Back', label: 'Back' },
    { value: 'Shoulders', label: 'Shoulders' },
    { value: 'Biceps', label: 'Biceps' },
    { value: 'Triceps', label: 'Triceps' },
    { value: 'Forearms', label: 'Forearms' },
    { value: 'Core', label: 'Core' },
    { value: 'Quads', label: 'Quads' },
    { value: 'Hamstrings', label: 'Hamstrings' },
    { value: 'Glutes', label: 'Glutes' },
    { value: 'Calves', label: 'Calves' },
    { value: 'FullBody', label: 'Full body' }
];

export const EXERCISE_CATEGORIES: { value: ExerciseCategory; label: string }[] = [
    { value: 'Strength', label: 'Strength' },
    { value: 'Cardio', label: 'Cardio' },
    { value: 'Mobility', label: 'Mobility' },
    { value: 'Plyometric', label: 'Plyometric' }
];

export function muscleGroupLabel(value: MuscleGroup): string {
    return MUSCLE_GROUPS.find(m => m.value === value)?.label ?? value;
}

export type Exercise = {
    id: string;
    name: string;
    description: string;
    primaryMuscleGroup: MuscleGroup;
    category: ExerciseCategory;
    secondaryMuscleGroups: MuscleGroup[];
    instructions: string[];
    tips: string[];
}

/** Body of the admin create and update calls. */
export type ExercisePayload = {
    name: string;
    description: string | null;
    primaryMuscleGroup: MuscleGroup;
    category: ExerciseCategory;
    secondaryMuscleGroups: MuscleGroup[];
    instructions: string[];
    tips: string[];
}
