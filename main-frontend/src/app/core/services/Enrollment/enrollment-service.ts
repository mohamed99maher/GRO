import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { EnrolledCourse } from '../../models/enrolled-course';

@Injectable({ providedIn: 'root' })
export class EnrollmentService {
  private readonly httpClient = inject(HttpClient);

  GetMyCourses(): Observable<{ data: EnrolledCourse[]; success: boolean; message: string; errors: null | string[] }> {
    return this.httpClient.get<{ data: EnrolledCourse[]; success: boolean; message: string; errors: null | string[] }>(
      `${environment.baseUrl}/Enrollments/my-courses`,
    );
  }
}
