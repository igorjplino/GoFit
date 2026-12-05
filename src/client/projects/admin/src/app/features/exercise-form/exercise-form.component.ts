import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormArray, FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButton, MatIconButton } from '@angular/material/button';
import { MatCard } from '@angular/material/card';
import { MatError, MatFormField, MatHint, MatLabel } from '@angular/material/form-field';
import { MatIcon } from '@angular/material/icon';
import { MatOption, MatSelect } from '@angular/material/select';
import { AdminExerciseService } from '../../core/services/admin-exercise.service';
import { ExerciseService } from '@gofit/shared/services/exercise.service';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';
import { TextInputComponent } from '@gofit/shared/components/text-input/text-input.component';
import {
  EXERCISE_CATEGORIES,
  ExerciseCategory,
  ExercisePayload,
  MUSCLE_GROUPS,
  MuscleGroup
} from '@gofit/shared/models/exercise';

/** Mirrors ExerciseDetailsValidator on the backend. */
const MAX_INSTRUCTIONS = 10;
const MAX_TIPS = 10;

// Creates an exercise on `exercise/create` and edits one on `exercise/:id/edit`.
@Component({
  selector: 'app-exercise-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCard,
    MatButton,
    MatIconButton,
    MatIcon,
    MatFormField,
    MatLabel,
    MatHint,
    MatError,
    MatSelect,
    MatOption,
    TextInputComponent
  ],
  templateUrl: './exercise-form.component.html',
  styleUrl: './exercise-form.component.scss'
})
export class ExerciseFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private adminExerciseService = inject(AdminExerciseService);
  private exerciseService = inject(ExerciseService);
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private snack = inject(SnackbarService);
  private destroyRef = inject(DestroyRef);

  readonly muscleGroups = MUSCLE_GROUPS;
  readonly categories = EXERCISE_CATEGORIES;
  readonly maxInstructions = MAX_INSTRUCTIONS;
  readonly maxTips = MAX_TIPS;

  /** Set in edit mode. */
  exerciseId: string | null = null;
  loaded = signal(true);
  submitting = signal(false);
  validationErrors?: string[];

  exerciseForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    description: ['', [Validators.minLength(3), Validators.maxLength(300)]],
    category: this.fb.control<ExerciseCategory | null>(null, Validators.required),
    primaryMuscleGroup: this.fb.control<MuscleGroup | null>(null, Validators.required),
    secondaryMuscleGroups: this.fb.nonNullable.control<MuscleGroup[]>([]),
    instructions: this.fb.array<FormControl<string>>([]),
    tips: this.fb.array<FormControl<string>>([])
  });

  get isEdit(): boolean {
    return this.exerciseId !== null;
  }

  get cancelLink(): string {
    return this.isEdit ? `/exercise/${this.exerciseId}` : '/exercise';
  }

  get instructions(): FormArray<FormControl<string>> {
    return this.exerciseForm.controls.instructions;
  }

  get tips(): FormArray<FormControl<string>> {
    return this.exerciseForm.controls.tips;
  }

  /** The primary muscle can't also be a secondary one. */
  get secondaryOptions() {
    const primary = this.exerciseForm.controls.primaryMuscleGroup.value;
    return this.muscleGroups.filter(m => m.value !== primary);
  }

  ngOnInit(): void {
    this.exerciseForm.controls.primaryMuscleGroup.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(primary => {
        const secondary = this.exerciseForm.controls.secondaryMuscleGroups;
        if (primary && secondary.value.includes(primary)) {
          secondary.setValue(secondary.value.filter(m => m !== primary));
        }
      });

    this.exerciseId = this.activatedRoute.snapshot.paramMap.get('id');

    if (!this.exerciseId) {
      this.addInstruction();
      return;
    }

    this.loaded.set(false);
    this.exerciseService.getExercise(this.exerciseId).subscribe({
      next: exercise => {
        this.exerciseForm.patchValue({
          name: exercise.name,
          description: exercise.description ?? '',
          category: exercise.category,
          primaryMuscleGroup: exercise.primaryMuscleGroup,
          secondaryMuscleGroups: exercise.secondaryMuscleGroups
        });
        exercise.instructions.forEach(step => this.addInstruction(step));
        exercise.tips.forEach(tip => this.addTip(tip));
        this.loaded.set(true);
      }
    });
  }

  addInstruction(value = ''): void {
    this.instructions.push(this.fb.nonNullable.control(value, [Validators.minLength(3), Validators.maxLength(300)]));
  }

  addTip(value = ''): void {
    this.tips.push(this.fb.nonNullable.control(value, [Validators.minLength(3), Validators.maxLength(200)]));
  }

  onSubmit(): void {
    if (this.exerciseForm.invalid || this.submitting()) {
      return;
    }

    this.submitting.set(true);
    this.validationErrors = undefined;

    const value = this.exerciseForm.getRawValue();
    const payload: ExercisePayload = {
      name: value.name!,
      description: value.description ? value.description : null,
      category: value.category!,
      primaryMuscleGroup: value.primaryMuscleGroup!,
      secondaryMuscleGroups: value.secondaryMuscleGroups,
      instructions: nonBlank(value.instructions),
      tips: nonBlank(value.tips)
    };

    const request$ = this.exerciseId
      ? this.adminExerciseService.updateExercise(this.exerciseId, payload)
      : this.adminExerciseService.createExercise(payload);

    request$.subscribe({
      next: id => {
        this.snack.success(this.isEdit ? 'Exercise updated' : 'Exercise created successfully');
        this.router.navigateByUrl(`/exercise/${this.exerciseId ?? id}`);
      },
      error: errors => {
        this.submitting.set(false);
        this.validationErrors = Array.isArray(errors) ? errors : undefined;
      }
    });
  }
}

/** Empty rows are left out rather than rejected. */
function nonBlank(items: string[]): string[] {
  return items.map(item => item.trim()).filter(item => item.length > 0);
}
