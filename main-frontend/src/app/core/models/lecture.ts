export interface MindMapNode {
  name: string;
  children: MindMapNode[];
}

export interface LectureDetails {
  id: number;
  moduleId: number;
  title: string;
  videoUrl: string | null;
  isFreePreview: boolean;
  durationInMinutes: number;
  displayOrder: number;
  fullTranscript: string;
  summaryPoints: string[];
  mindMap: MindMapNode;
}

export interface LectureResponse {
  data: LectureDetails;
  success: boolean;
  message: string;
  errors: null | string[];
}

export interface QuizQuestion {
  id: number;
  questionText: string;
  options: string[];
  correctAnswer: string;
  topic: string;
}

export interface QuizQuestionsResponse {
  data: QuizQuestion[];
  success: boolean;
  message: string;
  errors: null | string[];
}
