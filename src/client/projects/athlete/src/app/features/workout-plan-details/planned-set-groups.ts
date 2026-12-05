import { WorkoutSet } from '@gofit/shared/models/workout-plan';

/** Consecutive planned sets with the same targets, shown as one row ("3 sets of 10 reps at 60 kg"). */
export type PlannedSetGroup = {
    count: number;
    /** "10", or "8-12" for a range. */
    reps: string;
    /** Null when the set has no weight (bodyweight). */
    weight: number | null;
    /** "1:30", or null when there is no rest. */
    rest: string | null;
    warmUp: boolean;
    untilFailure: boolean;
};

/** Groups the sets in their planned order; only neighbours merge, so a warm-up stays ahead of the work sets. */
export function groupPlannedSets(sets: WorkoutSet[]): PlannedSetGroup[] {
    const groups: PlannedSetGroup[] = [];

    for (const set of [...sets].sort((a, b) => a.order - b.order)) {
        const group = toGroup(set);
        const last = groups.at(-1);

        if (last && sameTargets(last, group)) {
            last.count++;
        } else {
            groups.push(group);
        }
    }

    return groups;
}

export function formatRest(seconds: number): string | null {
    if (!seconds || seconds <= 0) {
        return null;
    }

    const whole = Math.round(seconds);
    const minutes = Math.floor(whole / 60);
    const remainder = whole % 60;

    return `${minutes}:${remainder.toString().padStart(2, '0')}`;
}

function toGroup(set: WorkoutSet): PlannedSetGroup {
    const reps = set.minRepetitions === set.maxRepetitions
        ? `${set.maxRepetitions}`
        : `${set.minRepetitions}–${set.maxRepetitions}`;

    return {
        count: 1,
        reps,
        weight: set.weight ? set.weight : null,
        rest: formatRest(set.resetTime),
        warmUp: set.warmUp,
        untilFailure: set.untilFailure
    };
}

function sameTargets(a: PlannedSetGroup, b: PlannedSetGroup): boolean {
    return a.reps === b.reps
        && a.weight === b.weight
        && a.rest === b.rest
        && a.warmUp === b.warmUp
        && a.untilFailure === b.untilFailure;
}
