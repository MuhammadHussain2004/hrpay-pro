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

import {
  Router,
  RouterLink
} from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import { Auth } from '../../core/services/auth';

@Component({
  selector: 'app-signup',
  imports: [
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './signup.html',
  styleUrl: './signup.css'
})
export class Signup {

  private fb = inject(FormBuilder);

  private auth = inject(Auth);

  private router = inject(Router);

  loading = signal(false);

  errorMessage = signal('');

  signupForm = this.fb.nonNullable.group({

    name: [
      '',
      [
        Validators.required,
        Validators.maxLength(100)
      ]
    ],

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
        Validators.minLength(8),
        Validators.maxLength(128)
      ]
    ],

    confirmPassword: [
      '',
      Validators.required
    ]

  });

  async signup(): Promise<void> {

    if (this.loading()) return;

    this.errorMessage.set('');

    if (this.signupForm.invalid) {

      this.signupForm.markAllAsTouched();

      return;
    }

    const {
      name,
      email,
      password,
      confirmPassword
    } = this.signupForm.getRawValue();

    if (!name.trim()) {

      this.errorMessage.set(
        'Please enter your name.'
      );

      return;
    }

    if (password !== confirmPassword) {

      this.errorMessage.set(
        'Passwords do not match.'
      );

      return;
    }

    this.loading.set(true);

    try {

      await this.auth.register({

        name: name.trim(),

        email: email.trim(),

        password

      });

      this.signupForm.reset();

      await this.router.navigate(['/login']);

    } catch (error: unknown) {

      if (error instanceof HttpErrorResponse) {

        if (error.status === 409) {

          this.errorMessage.set(
            'This email is already registered.'
          );

        } else if (error.status === 400) {

          this.errorMessage.set(
            'Please check your registration details.'
          );

        } else if (error.status === 429) {

          this.errorMessage.set(
            'Too many attempts. Please try again shortly.'
          );

        } else {

          this.errorMessage.set(
            'Unable to create account. Please try again.'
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
