import {
  Injectable,
  inject,
  signal,
  computed
} from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { firstValueFrom } from 'rxjs';

import {
  LoginRequest,
  LoginResponse
} from '../models/auth';

import { API_BASE_URL } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private http = inject(HttpClient);

  private storageKey = 'hrpay-token';

  private token = signal<string | null>(
    sessionStorage.getItem(this.storageKey)
  );

  isLoggedIn = computed(() =>
    this.token() !== null
  );

  async login(data: LoginRequest): Promise<void> {

    const response = await firstValueFrom(
      this.http.post<LoginResponse>(
        `${API_BASE_URL}/auth/login`,
        data
      )
    );

    sessionStorage.setItem(
      this.storageKey,
      response.token
    );

    this.token.set(response.token);
  }

  getToken(): string | null {

    return this.token();

  }

  logout(): void {

    sessionStorage.removeItem(this.storageKey);

    this.token.set(null);

    window.location.replace('/login');

  }
}
