import { Employee } from './employee';

export interface PayrollEmployee extends Employee {

  netSalary: number;

}

export interface PayrollReport {

  employees: PayrollEmployee[];

  totalBasicSalary: number;

  totalAllowances: number;

  totalDeductions: number;

  totalPayroll: number;

}
