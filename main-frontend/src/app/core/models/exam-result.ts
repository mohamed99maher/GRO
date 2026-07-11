
export interface QuestionReview {
  id: number;
  text: string;
  options: { label: string; value: string }[];
  userAnswer: string;
  correctAnswer: string;
  isCorrect: boolean;
}

export interface ExamDetail {
  questionId: number;
  questionText: string;
  selectedAnswer: string;
  correctAnswer: string;
  isCorrect: boolean;
}

export interface ExamHistoryItem {
  historyId: number;
  categoryId: number;
  score: number;
  totalQuestions: number;
  correctAnswers: number;
  takenAt: string;
  details: ExamDetail[];
}

export interface ExamHistoryResponse {
  data: ExamHistoryItem[];
  success: boolean;
  message: string;
  errors: any;
}
