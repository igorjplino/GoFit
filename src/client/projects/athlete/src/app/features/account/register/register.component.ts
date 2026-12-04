import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButton } from '@angular/material/button';
import { MatCard } from '@angular/material/card';
import { AccountService } from '@gofit/shared/services/account.service';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';
import { MatIcon } from '@angular/material/icon';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TextInputComponent } from '@gofit/shared/components/text-input/text-input.component';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatCard,
    MatButton,
    MatIcon,
    TextInputComponent
],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private accountService = inject(AccountService);
  private route = inject(Router);
  private snack = inject(SnackbarService);

  /** The page the user first asked for, handed back to login so sign-in still lands there. */
  private returnUrl: string | undefined = inject(ActivatedRoute).snapshot.queryParams['returnUrl'];
  readonly returnUrlParams = this.returnUrl ? { returnUrl: this.returnUrl } : null;

  validationErrors?: string[];
  submitting = signal(false);
  
  registerForm: FormGroup = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
  });

  onSubmit() {
    if (this.registerForm.invalid || this.submitting()) {
      return;
    }

    this.submitting.set(true);
    this.validationErrors = undefined;

    this.accountService.register(this.registerForm.value).subscribe({
      next: () => {
        this.submitting.set(false);
        this.snack.success('Registration successful');
        this.route.navigate(['/account/login'], { queryParams: this.returnUrlParams });
      },
      error: errors => {
        this.submitting.set(false);
        this.validationErrors = Array.isArray(errors) ? errors : undefined;
      }
    })
  }
}
