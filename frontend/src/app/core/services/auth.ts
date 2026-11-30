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
  LoginResponse,
  RegisterRequest,
  RegisterResponse,
  UserProfile,
  ForgotPasswordRequest,
  ForgotPasswordResponse
} from '../models/auth';

import { API_BASE_URL } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private http = inject(HttpClient);

  private storageKey = 'hrpay-token';

  private profileKey = 'hrpay-user';

  private token = signal<string | null>(
    sessionStorage.getItem(this.storageKey)
  );

  private userState = signal<UserProfile | null>(
    this.loadStoredUser()
  );

  user = this.userState.asReadonly();

  isLoggedIn = computed(() =>
    this.token() !== null
  );

  async register(
    data: RegisterRequest
  ): Promise<RegisterResponse> {

    return await firstValueFrom(
      this.http.post<RegisterResponse>(
        `${API_BASE_URL}/auth/register`,
        data
      )
    );
  }

  async forgotPassword(
    data: ForgotPasswordRequest
  ): Promise<ForgotPasswordResponse> {

    return await firstValueFrom(
      this.http.post<ForgotPasswordResponse>(
        `${API_BASE_URL}/auth/forgot-password`,
        data
      )
    );

  }

  async login(data: LoginRequest): Promise<void> {

    const response = await firstValueFrom(
      this.http.post<LoginResponse>(
        `${API_BASE_URL}/auth/login`,
        data
      )
    );

    const profile: UserProfile = {
      userId: response.userId,
      name: response.name,
      email: response.email
    };

    sessionStorage.setItem(
      this.storageKey,
      response.token
    );

    sessionStorage.setItem(
      this.profileKey,
      JSON.stringify(profile)
    );

    this.userState.set(profile);

    this.token.set(response.token);
  }

  getToken(): string | null {

    return this.token();

  }

  private loadStoredUser(): UserProfile | null {

    if (!this.token()) {
      return null;
    }

    const storedUser =
      sessionStorage.getItem(this.profileKey);

    if (!storedUser) {
      return null;
    }

    try {

      return JSON.parse(storedUser) as UserProfile;

    } catch {

      return null;

    }
  }

  logout(): void {

    sessionStorage.removeItem(this.storageKey);

    sessionStorage.removeItem(this.profileKey);

    this.token.set(null);

    this.userState.set(null);

    window.location.replace('/login');

  }
}
