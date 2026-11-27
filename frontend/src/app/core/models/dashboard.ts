import { PayrollEmployee } from './payroll';

export interface DashboardDepartment {

  name: string;

  count: number;

  percentage: number;

}

export interface DashboardReport {

  totalEmployees: number;

  totalPayroll: number;

  present: number;

  absent: number;

  onLeave: number;

  notMarked: number;

  attendanceRate: number;

  departments: DashboardDepartment[];

  recentEmployees: PayrollEmployee[];

}
