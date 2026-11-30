import {
  Component,
  inject,
  signal
} from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { RouterLink } from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import { Auth } from '../../core/services/auth';

@Component({
  selector: 'app-forgot-password',
  imports: [
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './forgot-password.html',
  styleUrls: [
    '../login/login.css',
    './forgot-password.css'
  ]
})
export class ForgotPassword {

  private fb = inject(FormBuilder);

  private auth = inject(Auth);

  loading = signal(false);

  errorMessage = signal('');

  successMessage = signal('');

  resetForm = this.fb.nonNullable.group({

    email: [
      '',
      [
        Validators.required,
        Validators.email,
        Validators.maxLength(150)
      ]
    ],

    newPassword: [
      '',
      [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(128)
      ]
    ],

    confirmPassword: [
      '',
      Validators.required
    ]

  });

  async resetPassword(): Promise<void> {

    if (this.loading()) return;

    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.resetForm.invalid) {

      this.resetForm.markAllAsTouched();

      return;
    }

    const data = this.resetForm.getRawValue();

    if (data.newPassword !== data.confirmPassword) {

      this.errorMessage.set(
        'Passwords do not match.'
      );

      return;
    }

    this.loading.set(true);

    try {

      const response = await this.auth.forgotPassword({
        ...data,
        email: data.email.trim()
      });

      this.successMessage.set(response.message);

      this.resetForm.reset();

    } catch (error: unknown) {

      if (error instanceof HttpErrorResponse) {

        if (error.status === 404) {

          this.errorMessage.set(
            'Account not found or password reset unavailable.'
          );

        } else if (error.status === 400) {

          this.errorMessage.set(
            'Please check your entered details.'
          );

        } else if (error.status === 429) {

          this.errorMessage.set(
            'Too many attempts. Try again shortly.'
          );

        } else {

          this.errorMessage.set(
            'Unable to reset password.'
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
