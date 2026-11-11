import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButton } from '@angular/material/button';
import { MatCard } from '@angular/material/card';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { AccountService } from '@gofit/shared/services/account.service';
import { ActivatedRoute, Router } from '@angular/router';
import { SnackbarService } from '@gofit/shared/services/snackbar.service';
import { APP_ROLE } from '@gofit/shared/constants/app-role';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCard,
    MatFormField,
    MatInput,
    MatLabel,
    MatButton
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  loginForm: FormGroup;
  returnUrl = '/';
  private appRole = inject(APP_ROLE);
  private snackbar = inject(SnackbarService);

  constructor(
    fb: FormBuilder,
    private accountService: AccountService,
    private router: Router,
    activatedRoute: ActivatedRoute
  ) {
    this.loginForm = fb.group({
      email: [''],
      password: ['']
    });

    const url = activatedRoute.snapshot.queryParams['returnUrl'];
    if (url) {
      this.returnUrl = url;
    }
  }

  onSubmit() {
    this.accountService.login(this.loginForm.value).subscribe({
      next: () => {
        this.accountService.getUserInfo().subscribe(user => {
          // Admins and athletes each have their own app; the API would refuse every call anyway.
          if (user.role !== this.appRole) {
            this.accountService.logout().subscribe();
            this.snackbar.error('This account cannot sign in to this app.');
            return;
          }

          this.router.navigateByUrl(this.returnUrl);
        });
      }
    });
  }
}
