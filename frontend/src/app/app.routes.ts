import { Routes } from '@angular/router';

import { Dashboard } from './pages/dashboard/dashboard';
import { Employees } from './pages/employees/employees';
import { Attendance } from './pages/attendance/attendance';
import { Payroll } from './pages/payroll/payroll';

export const routes: Routes = [

  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  { path: 'dashboard', component: Dashboard },

  { path: 'employees', component: Employees },

  { path: 'attendance', component: Attendance },

  { path: 'payroll', component: Payroll },

  { path: '**', redirectTo: 'dashboard' }

];
