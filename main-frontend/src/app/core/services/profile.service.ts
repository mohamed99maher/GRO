import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AuthResult } from '../models/auth';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;

  getProfile(): Observable<AuthResult<any>> {
    return this.http.get<AuthResult<any>>(`${this.baseUrl}/Account/profile`);
  }

  updateProfile(profile: any): Observable<AuthResult> {
    return this.http.put<AuthResult>(`${this.baseUrl}/Account/profile`, profile);
  }

  uploadProfilePicture(file: File): Observable<AuthResult<string>> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<AuthResult<string>>(
      `${this.baseUrl}/Account/upload-profile-picture`,
      formData,
    );
  }

  changePassword(dto: any): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/Account/change-password`, dto);
  }
}