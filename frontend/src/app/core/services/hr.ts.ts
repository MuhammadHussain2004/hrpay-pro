import {
  Injectable,
  inject,
  signal,
  computed
} from '@angular/core';

import { API_BASE_URL } from '../config/api.config';
import { HttpClient } from '@angular/common/http';

import { firstValueFrom } from 'rxjs';

import {
  Employee,
  EmployeeInput,
  AttendanceStatus
} from '../models/employee';

@Injectable({
  providedIn: 'root'
})
export class Hr {

  private http = inject(HttpClient);

  private apiUrl =
    `${API_BASE_URL}/employees`;

  private employeeState = signal<Employee[]>([]);

  employees = this.employeeState.asReadonly();

  loading = signal(false);

  loadError = signal('');

  

  constructor() {
    void this.loadEmployees();
  }

  async loadEmployees(): Promise<void> {

    if (this.loading()) return;

    this.loading.set(true);
    this.loadError.set('');

    try {

      const employees = await firstValueFrom(
        this.http.get<Employee[]>(this.apiUrl)
      );

      this.employeeState.set(employees);

    } catch (error) {

      this.loadError.set(
        'Unable to load employees from the server.'
      );

      console.error(error);

    } finally {

      this.loading.set(false);

    }
  }

  async addEmployee(data: EmployeeInput): Promise<void> {

    const employee = await firstValueFrom(
      this.http.post<Employee>(this.apiUrl, data)
    );

    this.employeeState.update(employees => [
      ...employees,
      employee
    ]);
  }

  async updateEmployee(
    id: number,
    data: EmployeeInput
  ): Promise<void> {

    const updatedEmployee = await firstValueFrom(
      this.http.put<Employee>(
        `${this.apiUrl}/${id}`,
        data
      )
    );

    this.employeeState.update(employees =>
      employees.map(employee =>
        employee.id === id
          ? updatedEmployee
          : employee
      )
    );
  }

  async deleteEmployee(id: number): Promise<void> {

    await firstValueFrom(
      this.http.delete<void>(
        `${this.apiUrl}/${id}`
      )
    );

    this.employeeState.update(employees =>
      employees.filter(employee =>
        employee.id !== id
      )
    );
  }

  
  async markAttendance(
    id: number,
    status: AttendanceStatus
  ): Promise<void> {

    const updatedEmployee = await firstValueFrom(
      this.http.patch<Employee>(
        `${this.apiUrl}/${id}/attendance`,
        { status }
      )
    );

    this.employeeState.update(employees =>
      employees.map(employee =>
        employee.id === id
          ? updatedEmployee
          : employee
      )
    );
  }
}
