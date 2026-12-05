import { Component, inject } from '@angular/core';
import { Exercise, muscleGroupLabel } from '@gofit/shared/models/exercise';
import { ExerciseService } from '@gofit/shared/services/exercise.service';
import { AdminExerciseService } from '../../core/services/admin-exercise.service';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatAnchor, MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { AccountService } from '@gofit/shared/services/account.service';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';
import { Permissions } from '@gofit/shared/constants/permissions';
import { ConfirmDialogComponent } from '@gofit/shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-exercise-details',
  standalone: true,
  imports: [MatButton, MatAnchor, MatIcon, RouterLink],
  templateUrl: './exercise-details.component.html',
  styleUrl: './exercise-details.component.scss'
})
export class ExerciseDetailsComponent {
  exercise?: Exercise;
  permissions = Permissions;
  muscleLabel = muscleGroupLabel;
  deleting = false;

  private exerciseService = inject(ExerciseService);
  private adminExerciseService = inject(AdminExerciseService);
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private dialog = inject(MatDialog);
  private snack = inject(SnackbarService);
  accountService = inject(AccountService);

  constructor() { }

  ngOnInit(): void {
    this.loadExercise();
  }

  loadExercise(): void {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    this.exerciseService.getExercise(id).subscribe({
      next: response => this.exercise = response
    });
  }

  onDelete(): void {
    const exercise = this.exercise;
    if (!exercise || this.deleting) {
      return;
    }

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete exercise',
        message: `Delete "${exercise.name}"? This cannot be undone.`,
        confirmLabel: 'Delete'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) {
        return;
      }

      this.deleting = true;

      this.adminExerciseService.deleteExercise(exercise.id).subscribe({
        next: () => {
          this.snack.success('Exercise deleted');
          this.router.navigateByUrl('/exercise');
        },
        error: errors => {
          this.deleting = false;
          // A 400 (the exercise is used in workouts) arrives as the validation messages.
          if (Array.isArray(errors)) {
            this.snack.error(errors.join(' '));
          }
        }
      });
    });
  }
}
