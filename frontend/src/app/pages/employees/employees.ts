import { Component, inject, signal, computed } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Hr } from '../../core/services/hr.ts';
import { Employee } from '../../core/models/employee';
import { ModalDirective }
  from '../../core/directives/modal.directive';


@Component({
  selector: 'app-employees',
  imports: [ReactiveFormsModule, DecimalPipe, ModalDirective],
  templateUrl: './employees.html',
  styleUrl: './employees.css'
})
export class Employees {

  hr = inject(Hr);

  private fb = inject(FormBuilder);

  search = signal('');

  selectedDepartment = signal('');

  showForm = false;
  saving = false;

  editingId: number | null = null;

  salaryError = '';

  departments = [
    'Development',
    'Finance',
    'Human Resources',
    'Operations',
    'Administration',
    'Sales',
    'Marketing'
  ];

  employeeForm = this.fb.nonNullable.group({

    name: ['', [
      Validators.required,
      Validators.pattern(/\S/)
    ]],

    email: ['', [
      Validators.required,
      Validators.email
    ]],

    department: ['', Validators.required],

    designation: ['', [
      Validators.required,
      Validators.pattern(/\S/)
    ]],

    basicSalary: [0, [
      Validators.required,
      Validators.min(1)
    ]],

    allowances: [0, [
      Validators.required,
      Validators.min(0)
    ]],

    deductions: [0, [
      Validators.required,
      Validators.min(0)
    ]]

  });

  filteredEmployees = computed(() => {

    const query = this.search().trim().toLowerCase();

    const department = this.selectedDepartment();

    return this.hr.employees().filter(employee => {
      const matchesSearch =
        employee.name.toLowerCase().includes(query) ||
        employee.email.toLowerCase().includes(query) ||
        employee.designation.toLowerCase().includes(query) ||
        `emp-${employee.id}`.includes(query);

      const matchesDepartment =
        department === '' ||
        employee.department === department;

      return matchesSearch && matchesDepartment;

    });

  });

  openAddForm(): void {

    this.editingId = null;

    this.employeeForm.reset();

    this.salaryError = '';

    this.showForm = true;

  }

  openEditForm(employee: Employee): void {

    this.editingId = employee.id;

    this.employeeForm.reset();

    this.employeeForm.patchValue(employee);

    this.salaryError = '';

    this.showForm = true;

  }

  closeForm(): void {

    this.showForm = false;

    this.editingId = null;

    this.employeeForm.reset();

    this.salaryError = '';

  }

  async saveEmployee(): Promise<void> {

    if (this.saving || this.hr.loading()) {
      return;
    }

    this.salaryError = '';

    if (this.employeeForm.invalid) {

      this.employeeForm.markAllAsTouched();

      return;
    }

    const data = this.employeeForm.getRawValue();

    if (
      data.deductions >
      data.basicSalary + data.allowances
    ) {

      this.salaryError =
        'Deductions cannot exceed gross salary.';

      return;
    }

    data.name = data.name.trim();

    data.designation = data.designation.trim();

    this.saving = true;

    try {

      if (this.editingId === null) {

        await this.hr.addEmployee(data);

      } else {

        await this.hr.updateEmployee(
          this.editingId,
          data
        );

      }

      this.closeForm();

    } catch (error) {

      console.error(error);

      alert('Unable to save employee. Check the data and server.');

    } finally {

      this.saving = false;

    }
  }

  async deleteEmployee(id: number): Promise<void> {

    if (this.saving || this.hr.loading()) {
      return;
    }

    const confirmed = confirm(
      'Are you sure you want to delete this employee?'
    );

    if (!confirmed) {
      return;
    }

    this.saving = true;

    try {

      await this.hr.deleteEmployee(id);

    } catch (error) {

      console.error(error);

      alert('Unable to delete employee.');

    } finally {

      this.saving = false;

    }
  }

}
