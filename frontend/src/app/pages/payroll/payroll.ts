import {
  Component,
  inject,
  computed,
  signal
} from '@angular/core';

import { DecimalPipe } from '@angular/common';

import { PayrollApi } from '../../core/services/payroll-api';

import { PayrollReport } from '../../core/models/payroll';

import { ModalDirective }
  from '../../core/directives/modal.directive';


@Component({
  selector: 'app-payroll',
  imports: [
    DecimalPipe,
    ModalDirective
  ],
  templateUrl: './payroll.html',
  styleUrl: './payroll.css'
})
export class Payroll {

  private payrollApi = inject(PayrollApi);

  private report = signal<PayrollReport | null>(null);

  loading = signal(false);

  loadError = signal('');

  selectedId = signal<number | null>(null);


  payrollEmployees = computed(() =>
    this.report()?.employees ?? []
  );


  totalBasicSalary = computed(() =>
    this.report()?.totalBasicSalary ?? 0
  );


  totalAllowances = computed(() =>
    this.report()?.totalAllowances ?? 0
  );


  totalDeductions = computed(() =>
    this.report()?.totalDeductions ?? 0
  );


  totalPayroll = computed(() =>
    this.report()?.totalPayroll ?? 0
  );


  selectedEmployee = computed(() =>
    this.payrollEmployees().find(
      employee => employee.id === this.selectedId()
    )
  );


  constructor() {

    void this.loadPayroll();

  }


  async loadPayroll(): Promise<void> {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);

    this.loadError.set('');

    try {

      const data =
        await this.payrollApi.getPayroll();

      this.report.set(data);

    } catch (error) {

      console.error(error);

      this.report.set(null);

      this.loadError.set(
        'Unable to load payroll report.'
      );

    } finally {

      this.loading.set(false);

    }

  }


  viewPayslip(id: number): void {

    this.selectedId.set(id);

  }


  closePayslip(): void {

    this.selectedId.set(null);

  }


  private escapeCsv(value: string | number): string {

    let text = String(value);

    if (
      typeof value === 'string' &&
      (
        /^\s*[=+\-@]/.test(text) ||
        /^[\t\r\n]/.test(text)
      )
    ) {

      text = "'" + text;

    }

    return '"' + text.replace(/"/g, '""') + '"';

  }


  exportPayroll(): void {

    const headers = [

      'Employee ID',
      'Employee Name',
      'Department',
      'Designation',
      'Basic Salary',
      'Allowances',
      'Deductions',
      'Net Salary'

    ];


    const rows = this.payrollEmployees().map(employee => [

      `EMP-${employee.id}`,

      employee.name,

      employee.department,

      employee.designation,

      employee.basicSalary,

      employee.allowances,

      employee.deductions,

      employee.netSalary

    ]);


    const csv = [headers, ...rows]

      .map(row =>
        row.map(value =>
          this.escapeCsv(value)
        ).join(',')
      )

      .join('\r\n');


    const blob = new Blob(

      ['\uFEFF', csv],

      { type: 'text/csv;charset=utf-8;' }

    );


    const url = URL.createObjectURL(blob);

    const link = document.createElement('a');

    link.href = url;

    link.download = 'HRPay-Payroll.csv';

    document.body.appendChild(link);

    link.click();

    link.remove();

    setTimeout(() => URL.revokeObjectURL(url), 1000);

  }

}
