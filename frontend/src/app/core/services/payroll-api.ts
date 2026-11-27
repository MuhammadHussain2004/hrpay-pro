import { Injectable, inject } from '@angular/core';
import { API_BASE_URL } from '../config/api.config';
import { HttpClient } from '@angular/common/http';

import { firstValueFrom } from 'rxjs';

import {
  PayrollReport,
  PayrollEmployee
} from '../models/payroll';

@Injectable({
  providedIn: 'root'
})
export class PayrollApi {

  private http = inject(HttpClient);

  private apiUrl =
    `${API_BASE_URL}/payroll`;;

  async getPayroll(): Promise<PayrollReport> {

    return await firstValueFrom(
      this.http.get<PayrollReport>(this.apiUrl)
    );

  }

  async getEmployeePayroll(
    id: number
  ): Promise<PayrollEmployee> {

    return await firstValueFrom(
      this.http.get<PayrollEmployee>(
        `${this.apiUrl}/${id}`
      )
    );

  }
}
