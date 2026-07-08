import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, catchError, filter, switchMap, take, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

let isRefreshing = false;
// ovo cuva refresh token, zahtevi tu cekaju, null dok refresh nije završen 
const refreshTokenSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

  if (token) {
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }

  return next(req).pipe(
    catchError(error => {
      if (error instanceof HttpErrorResponse && error.status === 401 && !req.url.includes('/api/auth')) {
        if (!isRefreshing) {
          isRefreshing = true;
          refreshTokenSubject.next(null);

          return authService.refreshToken().pipe(
            switchMap(res => {
              isRefreshing = false;
              refreshTokenSubject.next(res.token);
              return next(req.clone({ setHeaders: { Authorization: `Bearer ${res.token}` } }));
            }),
            catchError(refreshError => {
              isRefreshing = false;
              authService.logoutLocally();
              router.navigate(['/login']);
              return throwError(() => refreshError);
            })
          );
        }

        
        return refreshTokenSubject.pipe(
          filter(t => t !== null),
          take(1),
          switchMap(t =>
            next(req.clone({ setHeaders: { Authorization: `Bearer ${t!}` } }))
          )
        );
      }

      return throwError(() => error);
    })
  );
};
