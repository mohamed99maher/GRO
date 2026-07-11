import { inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  AuthResult,
  AuthTokens,
  GoogleLoginRequest,
  JwtPayload,
  LoginRequest,
  LoginResponse,
  RefreshResponse,
  RegisterRequest,
  ResetPasswordRequest,
  VerifyEmailOtpRequest,
} from '../models/auth';

const ACCESS_TOKEN_KEY = 'accessToken';
const REFRESH_TOKEN_KEY = 'refreshToken';
const IS_LOGGED_IN_KEY = 'isLoggedIn';
const CURRENT_USER_KEY = 'currentUser';
const USER_ROLE_KEY = 'userRole';

export interface CurrentUser {
  firstName: string;
  lastName: string;
  email: string;
  profilePictureUrl: string | null;
}


@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;

  readonly isLoggedIn = signal<boolean>(this.getAccessToken() !== null);
  readonly currentUser = signal<CurrentUser | null>(this.getStoredUser());
  readonly userRole = signal<string | null>(this.getStoredRole());

  constructor() {
    window.addEventListener('storage', (event) => {
      if (event.key === ACCESS_TOKEN_KEY || event.key === IS_LOGGED_IN_KEY || event.key === USER_ROLE_KEY) {
        this.isLoggedIn.set(this.getAccessToken() !== null);
        this.currentUser.set(this.getStoredUser());
        this.userRole.set(this.getStoredRole());
      }
    });
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/Auth/login`, {
      email: credentials.email.trim(),
      password: credentials.password,
    }).pipe(
      tap((res) => {
        if (res.success && res.data) {
          this.storeTokens(res.data);
        }
      }),
    );
  }

  register(payload: RegisterRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/Auth/register`, {
      firstName: payload.firstName!.trim(),
      lastName: payload.lastName!.trim(),
      email: payload.email.trim(),
      userName: payload.userName.trim(),
      password: payload.password,
    });
  }

  googleLogin(idToken: string): Observable<LoginResponse> {
    const payload: GoogleLoginRequest = { idToken };

    return this.http.post<LoginResponse>(`${this.baseUrl}/Auth/google-login`, payload).pipe(
      tap((res) => {
        if (res.success && res.data) {
          this.storeTokens(res.data);
        }
      }),
    );
  }

  refreshToken(): Observable<RefreshResponse> {
    const accessToken = this.getAccessToken() ?? '';
    const refreshToken = this.getRefreshToken() ?? '';

    return this.http.post<RefreshResponse>(`${this.baseUrl}/Auth/refresh`, {
      accessToken,
      refreshToken,
    }).pipe(
      tap((res) => {
        if (res.success && res.data) {
          this.storeTokens(res.data);
        }
      }),
    );
  }

  logout(): Observable<AuthResult> {
    const refreshToken = this.getRefreshToken() ?? '';

    return this.http.post<AuthResult>(`${this.baseUrl}/Auth/logout`, {
      refreshToken,
    }).pipe(
      tap(() => this.clearTokens()),
    );
  }

  resendEmailConfirmation(email: string): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/Auth/resend-email-confirmation`, {
      email: email.trim(),
    });
  }

confirmEmail(dto: VerifyEmailOtpRequest): Observable<AuthResult> {
  return this.http.post<AuthResult>(`${this.baseUrl}/Auth/confirm-email`, {
    email: dto.email.trim(),
    code: dto.code.trim(),
  });
}

  forgotPassword(email: string): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/Auth/forgot-password`, {
      email: email.trim(),
    });
  }

  resetPassword(dto: ResetPasswordRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/Auth/reset-password`, dto);
  }

  storeTokens(tokens: AuthTokens): void {
    localStorage.setItem(ACCESS_TOKEN_KEY, tokens.accessToken);
    localStorage.setItem(REFRESH_TOKEN_KEY, tokens.refreshToken);
    localStorage.setItem(IS_LOGGED_IN_KEY, 'true');

    const user: CurrentUser = {
      firstName: tokens.firstName ?? '',
      lastName: tokens.lastName ?? '',
      email: '',
      profilePictureUrl: tokens.profilePictureUrl ?? null,
    };
    localStorage.setItem(CURRENT_USER_KEY, JSON.stringify(user));

    const payload = this.decodeToken();
    const role = payload?.role ?? payload?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ?? null;
    if (role) {
      const normalizedRole = role.toLowerCase();
      localStorage.setItem(USER_ROLE_KEY, normalizedRole);
      this.userRole.set(normalizedRole);
    }

    this.isLoggedIn.set(true);
    this.currentUser.set(user);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(ACCESS_TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY);
  }

  private getStoredUser(): CurrentUser | null {
    const raw = localStorage.getItem(CURRENT_USER_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as CurrentUser;
    } catch {
      return null;
    }
  }

  private getStoredRole(): string | null {
    return localStorage.getItem(USER_ROLE_KEY);
  }

  private decodeToken(): JwtPayload | null {
    const token = this.getAccessToken();
    if (!token) return null;

    try {
      const payload = token.split('.')[1];
      const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
      return JSON.parse(atob(base64)) as JwtPayload;
    } catch {
      return null;
    }
  }

  clearTokens(): void {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
    localStorage.removeItem(IS_LOGGED_IN_KEY);
    localStorage.removeItem(CURRENT_USER_KEY);
    localStorage.removeItem(USER_ROLE_KEY);
    this.isLoggedIn.set(false);
    this.currentUser.set(null);
    this.userRole.set(null);
  }

  getErrorMessage(error: unknown, fallback = 'Something went wrong'): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message || error.message || fallback;
    }

    if (error instanceof Error) {
      return error.message || fallback;
    }

    return fallback;
  }
}