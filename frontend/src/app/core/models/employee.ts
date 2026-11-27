export type AttendanceStatus =
  'Present' | 'Absent' | 'On Leave' | 'Not Marked';

export interface Employee {

  id: number;
  name: string;
  email: string;
  department: string;
  designation: string;

  basicSalary: number;
  allowances: number;
  deductions: number;

  attendance: AttendanceStatus;

}

export type EmployeeInput =
  Omit<Employee, 'id' | 'attendance'>;
