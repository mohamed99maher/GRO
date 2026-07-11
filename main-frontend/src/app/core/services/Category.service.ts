import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { QuestionsResponse } from '../models/question';
import { ExamHistoryResponse } from '../models/exam-result';
import { CategoriesResponse } from '../models/category';

@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  private http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;

  getCategories(): Observable<CategoriesResponse> {
    return this.http.get<CategoriesResponse>(`${this.baseUrl}/Categories`);
  }

  getQuestions(): Observable<QuestionsResponse> {
    return this.http.get<QuestionsResponse>(`${this.baseUrl}/AI/diagnostic-exam`);
  }

  submitInterests(categoryId: number, categoryName: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/AI/submit-interests`, {
      categoryIds: categoryId,
      preferredTopics: [categoryName],
    });
  }

  submitExam(body: {
    batchId: string;
    categoryId: number;
    answers: { questionId: number; selectedAnswerText: string }[];
  }): Observable<any> {
    return this.http.post(`${this.baseUrl}/Exams/submit-exam`, body);
  }

  // getRoadmap(categoryId: number): Observable<RoadmapResponse> {
  //   return this.http.get<RoadmapResponse>(`${this.baseUrl}/Roadmaps/${categoryId}`);
  // }

  getExamHistory(): Observable<ExamHistoryResponse> {
    return this.http.get<ExamHistoryResponse>(`${this.baseUrl}/Exams/student-history`);
  }
}
