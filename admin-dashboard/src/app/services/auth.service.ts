import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';

export interface AuthData {
  accessToken: string;
  refreshToken: string;
  expiresInMinutes?: number;
  tokenType?: string;
  firstName?: string;
  lastName?: string;
  profilePictureUrl?: string;
}

export interface AuthResponse {
  data: AuthData;
  success: boolean;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly api = environment.apiUrl;

  readonly firstName = signal<string>(localStorage.getItem('first_name') || '');
  readonly lastName = signal<string>(localStorage.getItem('last_name') || '');
  readonly profilePictureUrl = signal<string>(localStorage.getItem('profile_picture_url') || '');

  readonly isAuthenticated = signal<boolean>(!!this.getAccessToken());

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.api}/auth/login`, { email, password }).pipe(
      tap(res => {
        const data = res.data || (res as any);
        if (data && data.accessToken) {
          this.saveTokens(data.accessToken, data.refreshToken);
          this.saveUserData(data.firstName || '', data.lastName || '', data.profilePictureUrl || '');
          this.isAuthenticated.set(true);
        }
      })
    );
  }

  refreshToken(): Observable<any> {
    const accessToken = this.getAccessToken() || '';
    const refreshToken = this.getRefreshToken() || '';
    return this.http.post<any>(`${this.api}/auth/refresh`, { accessToken, refreshToken }).pipe(
      tap(res => {
        const data = res.data || res;
        if (data && data.accessToken) {
          this.saveTokens(data.accessToken, data.refreshToken);
        }
      })
    );
  }

  logout() {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('first_name');
    localStorage.removeItem('last_name');
    localStorage.removeItem('profile_picture_url');
    this.firstName.set('');
    this.lastName.set('');
    this.profilePictureUrl.set('');
    this.isAuthenticated.set(false);
  }

  saveTokens(accessToken: string, refreshToken: string) {
    localStorage.setItem('accessToken', accessToken);
    localStorage.setItem('refreshToken', refreshToken);
  }

  saveUserData(firstName: string, lastName: string, profilePictureUrl: string) {
    localStorage.setItem('first_name', firstName);
    localStorage.setItem('last_name', lastName);
    localStorage.setItem('profile_picture_url', profilePictureUrl);
    this.firstName.set(firstName);
    this.lastName.set(lastName);
    this.profilePictureUrl.set(profilePictureUrl);
  }

  getAccessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

  getRefreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }
}
