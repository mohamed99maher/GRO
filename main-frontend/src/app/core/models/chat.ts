export interface ChatMessage {
  id: number;
  courseId: number;
  lectureId: number;
  question: string;
  answer: string;
  createdAt: string;
}

export interface ChatHistoryLecture {
  lectureId: number;
  lectureTitle: string;
  messages: ChatMessage[];
}

export interface ChatHistoryItem {
  courseId: number;
  courseTitle: string;
  lectures: ChatHistoryLecture[];
}

export interface ChatAskResponse {
  data: ChatMessage;
  success: boolean;
  message: string;
  errors: null | string[];
}

export interface ChatHistoryResponse {
  data: ChatHistoryItem[];
  success: boolean;
  message: string;
  errors: null | string[];
}

import { MindMapNode, QuizQuestion } from './lecture';

export interface UiMessage {
  id: number;
  role: 'ai' | 'user';
  text: string;
  type?: 'text' | 'summary' | 'mindmap' | 'quiz';
  summaryPoints?: string[];
  mindMap?: MindMapNode;
  quizQuestion?: QuizQuestion;
}
