import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ChatAskResponse, ChatHistoryResponse } from '../../models/chat';

@Injectable({
  providedIn: 'root',
})
export class ChatService {
  private readonly httpClient = inject(HttpClient);

  askQuestion(
    courseId: number,
    lectureId: number,
    question: string,
  ): Observable<ChatAskResponse> {
    return this.httpClient.post<ChatAskResponse>(`${environment.baseUrl}/Chat/ask`, {
      courseId,
      lectureId,
      question,
    });
  }

  getHistory(courseId: number): Observable<ChatHistoryResponse> {
    return this.httpClient.get<ChatHistoryResponse>(
      `${environment.baseUrl}/Chat/history/${courseId}`,
    );
  }
}
