import { Routes } from '@angular/router';

import { Dashboard } from './pages/dashboard/dashboard';
import { Employees } from './pages/employees/employees';
import { Attendance } from './pages/attendance/attendance';
import { Payroll } from './pages/payroll/payroll';
import { Login } from './pages/login/login';
import { Signup } from './pages/signup/signup';
import { isDevMode } from '@angular/core';

import { ForgotPassword } from './pages/forgot-password/forgot-password';
import {
  authGuard,
  guestGuard
} from './core/guards/auth.guard';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: 'login',
    component: Login,
    canActivate: [guestGuard]
  },

  {
    path: 'signup',
    component: Signup,
    canActivate: [guestGuard]
  },

  {
    path: 'forgot-password',
    component: ForgotPassword,
    canMatch: [() => isDevMode()],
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
    redirectTo: 'login'
  }

];
