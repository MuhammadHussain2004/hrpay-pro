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

import { Router } from '@angular/router';

import { Auth } from '../../core/services/auth';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  private fb = inject(FormBuilder);

  private auth = inject(Auth);

  private router = inject(Router);

  loading = signal(false);

  errorMessage = signal('');

  loginForm = this.fb.nonNullable.group({

    username: ['', Validators.required],

    password: ['', Validators.required]

  });

  async login(): Promise<void> {

    if (this.loading()) return;

    this.errorMessage.set('');

    if (this.loginForm.invalid) {

      this.loginForm.markAllAsTouched();

      return;

    }

    this.loading.set(true);

    try {

      await this.auth.login(
        this.loginForm.getRawValue()
      );

      this.loginForm.reset();

      await this.router.navigate(
        ['/dashboard']
      );

    } catch (error: any) {

      if (error.status === 401) {

        this.errorMessage.set(
          'Invalid username or password.'
        );

      } else if (error.status === 429) {

        this.errorMessage.set(
          'Too many login attempts. Try again shortly.'
        );

      } else {

        this.errorMessage.set(
          'Unable to connect to the server.'
        );

      }

    } finally {

      this.loading.set(false);

    }
  }
}
