import { Routes } from '@angular/router';

import { Dashboard } from './pages/dashboard/dashboard';

import { Employees } from './pages/employees/employees';

import { Attendance } from './pages/attendance/attendance';

import { Payroll } from './pages/payroll/payroll';

import { Login } from './pages/login/login';

import {
  authGuard,
  guestGuard
} from './core/guards/auth.guard';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },

  {
    path: 'login',
    component: Login,
    canActivate: [guestGuard]
  },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },

  {
    path: 'employees',
    component: Employees,
    canActivate: [authGuard]
  },

  {
    path: 'attendance',
    component: Attendance,
    canActivate: [authGuard]
  },

  {
    path: 'payroll',
    component: Payroll,
    canActivate: [authGuard]
  },

  {
    path: '**',
    redirectTo: 'dashboard'
  }

];
