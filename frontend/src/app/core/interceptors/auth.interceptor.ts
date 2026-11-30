import { inject } from '@angular/core';

import { HttpInterceptorFn } from '@angular/common/http';

import { catchError, throwError } from 'rxjs';

import { Auth } from '../services/auth';

import { API_BASE_URL } from '../config/api.config';

export const authInterceptor: HttpInterceptorFn =
  (req, next) => {

    const auth = inject(Auth);

    const token = auth.getToken();

    const isApiRequest =
      req.url.startsWith(`${API_BASE_URL}/`);

    const isLoginRequest =
      req.url === `${API_BASE_URL}/auth/login`;

    if (!token || !isApiRequest || isLoginRequest) {

      return next(req);

    }

    const authRequest = req.clone({

      setHeaders: {
        Authorization: `Bearer ${token}`
      }

    });

    return next(authRequest).pipe(

      catchError(error => {

        if (
          error.status === 401 &&
          auth.getToken() === token
        ) {

          auth.logout();

        }

        return throwError(() => error);

      })

    );
  };
