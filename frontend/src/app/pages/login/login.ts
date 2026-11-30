import {
  Component,
  inject,
  signal,
  isDevMode
} from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  Router,
  RouterLink
} from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import { Auth } from '../../core/services/auth';

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  private fb = inject(FormBuilder);

  private auth = inject(Auth);

  private router = inject(Router);

  readonly showForgotPassword = isDevMode();

  loading = signal(false);

  errorMessage = signal('');

  loginForm = this.fb.nonNullable.group({

    email: [
      '',
      [
        Validators.required,
        Validators.email,
        Validators.maxLength(150)
      ]
    ],

    password: [
      '',
      [
        Validators.required,
        Validators.maxLength(128)
      ]
    ]

  });

  async login(): Promise<void> {

    if (this.loginForm.invalid) {

      this.loginForm.markAllAsTouched();

      this.errorMessage.set(
        'Please enter a valid email address and password.'
      );

      return;

    }

    this.loading.set(true);

    try {

      const { email, password } =
        this.loginForm.getRawValue();

      await this.auth.login({
        email: email.trim(),
        password
      });

      this.loginForm.reset();

      await this.router.navigate(['/dashboard']);

    } catch (error: unknown) {

      if (error instanceof HttpErrorResponse) {

        if (error.status === 400) {

          this.errorMessage.set(
            'Please enter a valid email and password.'
          );

        } else if (error.status === 401) {

          this.errorMessage.set(
            'Invalid email or password.'
          );

        } else if (error.status === 429) {

          this.errorMessage.set(
            'Too many attempts. Try again shortly.'
          );

        } else if (error.status === 0) {

          this.errorMessage.set(
            'Unable to connect to the server.'
          );

        } else {

          this.errorMessage.set(
            'Server error. Please try again.'
          );

        }

      } else {

        this.errorMessage.set(
          'An unexpected error occurred.'
        );

      }

    } finally {

      this.loading.set(false);

    }
  }
}
