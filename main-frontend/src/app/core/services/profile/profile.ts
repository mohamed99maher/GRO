import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { BackendProfileData, BackendApiResponse, InstructorFormModel, StudentFormModel } from '../../models/profile';

@Injectable({
  providedIn: 'root',
})
export class Profile {
  private readonly baseUrl = environment.baseUrl;
  private currentProfile: BackendProfileData | null = null;
  readonly profileData = signal<BackendProfileData | null>(null);

  constructor(private http: HttpClient) {}

  getProfile(): Observable<BackendApiResponse> {
    return this.http.get<BackendApiResponse>(`${this.baseUrl}/Account/profile`).pipe(
      tap((res) => {
        if (res.success) {
          this.currentProfile = res.data;
          this.profileData.set(res.data);
        }
      })
    );
  }

  updateProfile(data: BackendProfileData): Observable<BackendApiResponse> {
    return this.http.put<BackendApiResponse>(`${this.baseUrl}/Account/profile`, data);
  }

  uploadProfilePicture(file: File): Observable<BackendApiResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<BackendApiResponse>(
      `${this.baseUrl}/Account/upload-profile-picture`,
      formData
    );
  }

  mapToInstructorForm(api: BackendProfileData): InstructorFormModel {
    return {
      firstName: api.firstName,
      lastName: api.lastName,
      biography: api.biography ?? '',
      jobTitle: api.jobTitle ?? '',
      specialization: api.specialization ?? '',
      yearsOfExperience: api.yearsOfExperience,
      skills: api.skills ?? [],
      linkedin: api.linkedIn ?? '',
      github: api.github ?? '',
    };
  }

  mapInstructorToApi(form: InstructorFormModel): BackendProfileData {
    return {
      ...this.currentProfile!,
      firstName: form.firstName,
      lastName: form.lastName,
      biography: form.biography || null,
      jobTitle: form.jobTitle || null,
      specialization: form.specialization || null,
      yearsOfExperience: form.yearsOfExperience,
      skills: form.skills,
      linkedIn: form.linkedin || null,
      github: form.github || null,
    };
  }

    mapToStudentForm(api: BackendProfileData): StudentFormModel {
    return {
      firstName: api.firstName,
      lastName: api.lastName,
      biography: api.biography ?? '',
      interest: api.interests?.[0]?.categoryName ?? '',
      categoryId: api.interests?.[0]?.categoryId ?? 0,
      skillLevel: api.adaptiveLevel ?? '',
      tags: api.interests?.[0]?.preferredTopics
        ? api.interests[0].preferredTopics.split(',').map(t => t.trim())
        : [],
    };
  }

  mapStudentToApi(form: StudentFormModel): BackendProfileData {
    return {
      ...this.currentProfile!,
      firstName: form.firstName,
      lastName: form.lastName,
      biography: form.biography || null,
      adaptiveLevel: form.skillLevel || null,
      interests: form.interest
        ? [{
            categoryId: form.categoryId,
            categoryName: form.interest,
            preferredTopics: form.tags.join(', '),
          }]
        : [],
    };
  }
}