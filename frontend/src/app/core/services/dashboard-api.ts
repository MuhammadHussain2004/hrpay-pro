import { Injectable, inject } from '@angular/core';
import { API_BASE_URL } from '../config/api.config';
import { HttpClient } from '@angular/common/http';

import { firstValueFrom } from 'rxjs';

import { DashboardReport } from '../models/dashboard';

@Injectable({
  providedIn: 'root'
})
export class DashboardApi {

  private http = inject(HttpClient);

  private apiUrl =
    `${API_BASE_URL}/dashboard`;

  async getDashboard(): Promise<DashboardReport> {

    return await firstValueFrom(
      this.http.get<DashboardReport>(this.apiUrl)
    );

  }
}
