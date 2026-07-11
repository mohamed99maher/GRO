import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LearningPathItem, RoadmapResponse } from '../models/roadmap';
import { QuestionsResponse } from '../models/question';

export interface PhaseSubmitBody {
  roadmapId: number;
  phaseNumber: number;
  batchId?: string;
  answers: { questionId: number; selectedAnswerText: string }[];
}

export interface PhaseSubmitResponse {
  success: boolean;
  message: string;
  data: {
    totalQuestions: number;
    correctAnswers: number;
    scorePercentage: number;
    isPassed: boolean;
    message: string;
    results: { questionId: number; questionText: string; selectedAnswer: string; correctAnswer: string; isCorrect: boolean }[];
  } | null;
  errors: any;
}

@Injectable({
  providedIn: 'root',
})
export class RoadmapService {
  private http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;

  getRoadmap(): Observable<RoadmapResponse> {
    return this.http.get<RoadmapResponse>(`${this.baseUrl}/Roadmaps`);
  }

  getRoadmapById(id: number): Observable<RoadmapResponse> {
    return this.http.get<RoadmapResponse>(`${this.baseUrl}/Roadmaps/${id}`);
  }

  getLearningPaths(): Observable<{ data: LearningPathItem[]; success: boolean; message: string; errors: null | string[] }> {
    return this.http.get<{ data: LearningPathItem[]; success: boolean; message: string; errors: null | string[] }>(
      `${this.baseUrl}/Roadmaps/all`,
    );
  }

  getPhaseExam(roadmapId: number, phaseNumber: number): Observable<QuestionsResponse> {
    return this.http.get<QuestionsResponse>(`${this.baseUrl}/Roadmaps/${roadmapId}/phase/${phaseNumber}/exam`);
  }

  getFinalExam(roadmapId: number): Observable<QuestionsResponse> {
    return this.http.get<QuestionsResponse>(`${this.baseUrl}/Roadmaps/${roadmapId}/exam/final`);
  }

  submitPhaseExam(body: PhaseSubmitBody): Observable<PhaseSubmitResponse> {
    return this.http.post<PhaseSubmitResponse>(
      `${this.baseUrl}/Roadmaps/phase-exam/submit`,
      { roadmapId: body.roadmapId, phaseNumber: body.phaseNumber, batchId: body.batchId, answers: body.answers },
    );
  }

  submitFinalExam(body: PhaseSubmitBody): Observable<PhaseSubmitResponse> {
    return this.http.post<PhaseSubmitResponse>(
      `${this.baseUrl}/Roadmaps/final-exam/submit`,
      { roadmapId: body.roadmapId, phaseNumber: body.phaseNumber, batchId: body.batchId, answers: body.answers },
    );
  }

  generateFinalExam(roadmapId: number): Observable<{ success: boolean; message: string; errors: any }> {
    return this.http.post<{ success: boolean; message: string; errors: any }>(
      `${this.baseUrl}/Roadmaps/final-exam/generate/${roadmapId}`,
      {},
    );
  }
}
