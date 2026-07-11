import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { LectureResponse, QuizQuestionsResponse } from '../../models/lecture';

@Injectable({
  providedIn: 'root',
})
export class LectureService {
  private readonly httpClient = inject(HttpClient);

  getLectureDetails(lectureId: number): Observable<LectureResponse> {
    return this.httpClient.get<LectureResponse>(
      `${environment.baseUrl}/Lectures/${lectureId}`,
    );
  }

  getLectureQuestions(lectureId: number): Observable<QuizQuestionsResponse> {
    return this.httpClient.get<QuizQuestionsResponse>(
      `${environment.baseUrl}/Lectures/${lectureId}/questions`,
    );
  }
}
