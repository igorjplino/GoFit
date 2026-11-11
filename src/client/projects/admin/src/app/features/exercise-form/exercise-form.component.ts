import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButton } from '@angular/material/button';
import { MatCard } from '@angular/material/card';
import { AdminExerciseService } from '../../core/services/admin-exercise.service';
import { ExerciseService } from '@gofit/shared/services/exercise.service';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';
import { TextInputComponent } from '@gofit/shared/components/text-input/text-input.component';

// Creates an exercise on `exercise/create` and edits one on `exercise/:id/edit`.
@Component({
  selector: 'app-exercise-form',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCard,
    MatButton,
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

  /** Set in edit mode. */
  exerciseId: string | null = null;
  loaded = signal(true);
  submitting = signal(false);
  validationErrors?: string[];

  exerciseForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    description: ['', [Validators.minLength(3), Validators.maxLength(300)]]
  });

  get isEdit(): boolean {
    return this.exerciseId !== null;
  }

  get cancelLink(): string {
    return this.isEdit ? `/exercise/${this.exerciseId}` : '/exercise';
  }

  ngOnInit(): void {
    this.exerciseId = this.activatedRoute.snapshot.paramMap.get('id');

    if (!this.exerciseId) {
      return;
    }

    this.loaded.set(false);
    this.exerciseService.getExercise(this.exerciseId).subscribe({
      next: exercise => {
        this.exerciseForm.patchValue({
          name: exercise.name,
          description: exercise.description ?? ''
        });
        this.loaded.set(true);
      }
    });
  }

  onSubmit(): void {
    if (this.exerciseForm.invalid || this.submitting()) {
      return;
    }

    this.submitting.set(true);
    this.validationErrors = undefined;

    const { name, description } = this.exerciseForm.value;
    const payload = {
      name: name!,
      description: description ? description : null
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
