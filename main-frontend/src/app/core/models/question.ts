export interface Question {
  id: number;
  batchId: string;
  text: string;
  options: { label: string; value: string }[];
}

export type QuestionStatus = 'completed' | 'current' | 'upcoming' | 'skipped';

export interface ApiQuestion {
  id: number;
  batchId: string;
  topic: string;
  questionText: string;
  options: string[];
}

export interface QuestionsResponse {
  data: ApiQuestion[];
  success: boolean;
  message: string;
  errors: any;
}
