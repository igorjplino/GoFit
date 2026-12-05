import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, debounceTime, distinctUntilChanged } from 'rxjs';
import { ExerciseService } from '@gofit/shared/services/exercise.service';
import { Exercise, muscleGroupLabel } from '@gofit/shared/models/exercise';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { Pagination } from '@gofit/shared/models/pagination';
import { MatCard, MatCardContent } from '@angular/material/card';
import { RouterLink } from '@angular/router';
import { MatIcon } from '@angular/material/icon';
import { MatAnchor } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { AccountService } from '@gofit/shared/services/account.service';
import { Permissions } from '@gofit/shared/constants/permissions';

@Component({
  selector: 'app-exercise',
  standalone: true,
  imports: [
    MatCard,
    MatCardContent,
    MatAnchor,
    MatFormFieldModule,
    MatIcon,
    MatInputModule,
    MatPaginator,
    RouterLink
  ],
  templateUrl: './exercise.component.html',
  styleUrl: './exercise.component.scss'
})
export class ExerciseComponent implements OnInit {
  private exerciseService = inject(ExerciseService);
  private destroyRef = inject(DestroyRef);
  accountService = inject(AccountService);

  exercises?: Pagination<Exercise>;
  permissions = Permissions;
  muscleLabel = muscleGroupLabel;

  pageNumber = 1;
  pageSize = 12;
  readonly pageSizeOptions = [12, 24, 48];
  name = '';

  private search$ = new Subject<string>();

  ngOnInit(): void {
    this.search$
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe(name => {
        this.name = name;
        this.pageNumber = 1;
        this.getExercises();
      });

    this.getExercises();
  }

  onSearch(value: string): void {
    this.search$.next(value.trim());
  }

  onPage(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.getExercises();
  }

  getExercises(): void {
    this.exerciseService.getExercises({
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      name: this.name || undefined
    }).subscribe({
      next: response => {
        // A page past the end comes back empty with total 0; fall back to the first page.
        if (response.items.length === 0 && this.pageNumber > 1) {
          this.pageNumber = 1;
          this.getExercises();
          return;
        }

        this.exercises = response;
      }
    });
  }
}
