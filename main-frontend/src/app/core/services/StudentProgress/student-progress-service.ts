import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class StudentProgressService {
  private readonly httpClient = inject(HttpClient);

  markLessonComplete(courseId: number, lessonId: number): Observable<any> {
    return this.httpClient.post(
      `${environment.baseUrl}/student-progress/complete`,
      { courseId, lessonId },
    );
  }

  getCourseProgress(courseId: number): Observable<any> {
    return this.httpClient.get(`${environment.baseUrl}/student-progress/${courseId}`);
  }
}
