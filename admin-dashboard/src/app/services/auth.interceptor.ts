import { HttpInterceptorFn, HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError, BehaviorSubject, filter, take, map } from 'rxjs';

let isRefreshing = false;
const refreshTokenSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  let authReq = req;
  const token = authService.getAccessToken();

  if (token && !req.url.includes('/auth/login') && !req.url.includes('/auth/refresh')) {
    authReq = req.clone({
      headers: req.headers.set('Authorization', `Bearer ${token}`)
    });
  }

  console.log(`[HTTP Request] ${req.method} ${req.url}`);

  return next(authReq).pipe(
    map((event) => {
      if (event instanceof HttpResponse && event.body) {
        const body = event.body as any;
        if (body.success === true && body.data !== undefined) {
          console.log(`[HTTP Response] Unwrapping body.data for ${req.method} ${req.url}`);
          return event.clone({ body: body.data });
        }
      }
      return event;
    }),
    catchError((error) => {
      if (error instanceof HttpErrorResponse && error.status === 401) {
        console.warn(`[HTTP 401] Unauthorized on ${req.method} ${req.url}`);

        if (req.url.includes('/auth/login') || req.url.includes('/auth/refresh')) {
          console.error('[HTTP 401] Auth request failed. Logging out...');
          authService.logout();
          router.navigate(['/login']);
          return throwError(() => error);
        }

        if (!isRefreshing) {
          isRefreshing = true;
          refreshTokenSubject.next(null);
          console.log('[Token Refresh] Initiating token refresh process...');

          return authService.refreshToken().pipe(
            switchMap((res) => {
              isRefreshing = false;
              const data = res.data || res;
              const newToken = data.accessToken;
              console.log('[Token Refresh] Token refresh succeeded. Retrying queued requests...');
              refreshTokenSubject.next(newToken);
              return next(req.clone({
                headers: req.headers.set('Authorization', `Bearer ${newToken}`)
              }));
            }),
            catchError((refreshErr) => {
              isRefreshing = false;
              console.error('[Token Refresh] Token refresh failed. Logging out...');
              authService.logout();
              router.navigate(['/login']);
              return throwError(() => refreshErr);
            })
          );
        } else {
          console.log(`[Token Refresh] Queueing request: ${req.method} ${req.url} until refresh completes...`);
          return refreshTokenSubject.pipe(
            filter(t => t !== null),
            take(1),
            switchMap((newToken) => {
              console.log(`[Token Refresh] Retrying queued request: ${req.method} ${req.url}`);
              return next(req.clone({
                headers: req.headers.set('Authorization', `Bearer ${newToken}`)
              }));
            })
          );
        }
      }
      return throwError(() => error);
    })
  );
};
